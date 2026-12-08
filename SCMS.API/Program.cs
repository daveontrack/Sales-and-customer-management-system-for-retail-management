using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SCMS.API.Data;
using SCMS.API.Models;
using SCMS.API.Services;

// Load .env file if present (simple KEY=VALUE parser). Last value wins for duplicate keys.
var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");
if (File.Exists(envPath))
{
    var parsed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    var preExisting = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var line in File.ReadAllLines(envPath))
    {
        var trimmed = line.Trim();
        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#")) continue;
        var idx = trimmed.IndexOf('=');
        if (idx <= 0) continue;
        var key = trimmed[..idx].Trim();
        var val = trimmed[(idx + 1)..].Trim().Trim('"');
        if (string.IsNullOrEmpty(key)) continue;
        if (Environment.GetEnvironmentVariable(key) != null && !parsed.ContainsKey(key))
            preExisting.Add(key);
        parsed[key] = val;
    }
    foreach (var kv in parsed)
    {
        if (preExisting.Contains(kv.Key)) continue;
        Environment.SetEnvironmentVariable(kv.Key, kv.Value);
    }
}

// Convert a postgresql:// (or postgres://) URI into an Npgsql connection string if needed.
static string? NormalizeConnectionString(string? value)
{
    if (string.IsNullOrWhiteSpace(value)) return value;
    value = value.Trim().Trim('"');
    if (value.Contains('=') || value.Contains(';')) return value; // already key/value form
    if (!value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
        !value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)) return value;
    try
    {
        var uri = new Uri(value);
        var userInfo = uri.UserInfo.Split(':', 2);
        var user = Uri.UnescapeDataString(userInfo.Length > 0 ? userInfo[0] : "postgres");
        var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "";
        var database = uri.AbsolutePath.Trim('/');
        if (string.IsNullOrEmpty(database)) database = "postgres";
        var port = uri.Port > 0 ? uri.Port : 5432;
        var sb = new StringBuilder();
        sb.Append($"Host={uri.Host};Port={port};Database={database};Username={user};");
        if (!string.IsNullOrEmpty(password)) sb.Append($"Password={password};");
        sb.Append("SSL Mode=Require;Trust Server Certificate=true");
        return sb.ToString();
    }
    catch { return value; }
}

var builder = WebApplication.CreateBuilder(args);

// Allow environment variables to override appsettings (e.g. SUPABASE_CONNECTION_STRING)
var supabaseConn = NormalizeConnectionString(Environment.GetEnvironmentVariable("SUPABASE_CONNECTION_STRING")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL"));
if (!string.IsNullOrWhiteSpace(supabaseConn))
{
    builder.Configuration["ConnectionStrings:DefaultConnection"] = supabaseConn;
}

// JWT overrides from .env (JWT__Key / JWT__Issuer)
var jwtKeyEnv = Environment.GetEnvironmentVariable("JWT__Key") ?? Environment.GetEnvironmentVariable("JWT_KEY");
var jwtIssuerEnv = Environment.GetEnvironmentVariable("JWT__Issuer") ?? Environment.GetEnvironmentVariable("JWT_ISSUER");
if (!string.IsNullOrWhiteSpace(jwtKeyEnv)) builder.Configuration["Jwt:Key"] = jwtKeyEnv;
if (!string.IsNullOrWhiteSpace(jwtIssuerEnv)) builder.Configuration["Jwt:Issuer"] = jwtIssuerEnv;

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SCMS API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer {token}'"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            Array.Empty<string>()
        }
    });
});

var connStr = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Port=5432;Database=scms;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(connStr));

var jwtKey = builder.Configuration["Jwt:Key"] ?? "scms-dev-secret-key-change-in-production-please-32chars";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "scms-api";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtIssuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(p =>
        p.WithOrigins("http://localhost:8443", "http://localhost:5173", "http://localhost:3000")
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials());
});

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AuditService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
// Block inactive employees even if they hold a valid JWT.
app.Use(async (context, next) =>
{
    if (context.User?.Identity?.IsAuthenticated == true)
    {
        var userIdClaim = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? context.User.FindFirst("sub")?.Value;
        if (Guid.TryParse(userIdClaim, out var userId))
        {
            using var scope = context.RequestServices.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var active = await db.Users.AnyAsync(u => u.UserId == userId && u.IsActive);
            if (!active)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "Account is inactive." });
                return;
            }
        }
    }
    await next();
});
app.MapControllers();

// Auto-migrate + seed on startup (development convenience)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    if (app.Environment.IsDevelopment())
    {
        Seeder.Seed(db);
    }
}

app.Run();
