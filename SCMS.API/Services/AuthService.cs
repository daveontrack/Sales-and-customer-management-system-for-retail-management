using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SCMS.API.Data;
using SCMS.API.Models;

namespace SCMS.API.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    public AuthService(AppDbContext db, IConfiguration config) { _db = db; _config = config; }

    public async Task<(string accessToken, User user)?> LoginAsync(string username, string password)
    {
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Username == username);
        if (user == null || !user.IsActive) return null;
        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;

        var key = _config["Jwt:Key"] ?? "scms-dev-secret-key-change-in-production-please-32chars";
        var issuer = _config["Jwt:Issuer"] ?? "scms-api";
        var creds = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role?.RoleName ?? ""),
            new Claim("username", user.Username)
        };
        var token = new JwtSecurityToken(issuer, issuer, claims, expires: DateTime.UtcNow.AddHours(8), signingCredentials: creds);
        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);
        return (accessToken, user);
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, string current, string newPassword)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return false;
        if (!BCrypt.Net.BCrypt.Verify(current, user.PasswordHash)) return false;
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }
}

public class AuditService
{
    private readonly AppDbContext _db;
    public AuditService(AppDbContext db) { _db = db; }
    public async Task LogAsync(Guid? actorUserId, string action, string entityName, Guid? entityId, object? oldValues = null, object? newValues = null)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = actorUserId,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            OldValues = oldValues == null ? null : System.Text.Json.JsonSerializer.Serialize(oldValues),
            NewValues = newValues == null ? null : System.Text.Json.JsonSerializer.Serialize(newValues)
        });
        await _db.SaveChangesAsync();
    }
}

public static class Seeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Roles.Any())
        {
            var roles = new[] { "Administrator", "Manager", "Cashier", "Inventory Staff" };
            foreach (var r in roles)
                db.Roles.Add(new Role { RoleName = r, Description = r });
            db.SaveChanges();
        }
        // Development/test accounts (idempotent upsert; only these usernames are touched)
        var roleMap = db.Roles.ToDictionary(r => r.RoleName, r => r.RoleId);
        var devAccounts = new (string name, string username, string role)[]
        {
            ("Abel Tesfaye", "admin", "Administrator"),
            ("Mekdes Alemu", "manager", "Manager"),
            ("Hana Bekele", "cashier", "Cashier"),
            ("Samuel Tesfaye", "inventory", "Inventory Staff"),
        };
        var devPassword = "DevPass123!";
        foreach (var s in devAccounts)
        {
            if (!roleMap.TryGetValue(s.role, out var roleId)) continue;
            var existing = db.Users.FirstOrDefault(u => u.Username == s.username);
            if (existing == null)
            {
                db.Users.Add(new User
                {
                    FullName = s.name,
                    Username = s.username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(devPassword),
                    RoleId = roleId,
                    IsActive = true
                });
            }
            else
            {
                existing.FullName = s.name;
                existing.RoleId = roleId;
                existing.PasswordHash = BCrypt.Net.BCrypt.HashPassword(devPassword);
                existing.IsActive = true;
                existing.UpdatedAt = DateTime.UtcNow;
            }
        }
        db.SaveChanges();
        if (!db.Categories.Any())
        {
            foreach (var c in new[] { ("Beverages", "Coffee, water and drinks"), ("Pantry", "Everyday grocery staples"), ("Household", "Cleaning and household essentials") })
                db.Categories.Add(new Category { CategoryName = c.Item1, Description = c.Item2 });
            db.SaveChanges();
        }

        // Sample data (idempotent)
        // Sample products (upsert by SKU)
        {
            var adminUser = db.Users.First(u => u.Username == "admin");
            var categories = db.Categories.ToDictionary(c => c.CategoryName, c => c.CategoryId);

            var supplierSeeds = new[]
            {
                new Supplier { SupplierName = "Addis Wholesale Trading", Phone = "+251 911 610 200", Email = "sales@addis.example", Address = "Merkato, Addis Ababa", IsActive = true },
                new Supplier { SupplierName = "Ethio Coffee Exporters", Phone = "+251 911 720 300", Email = "info@ethiocoffee.example", Address = "Bole, Addis Ababa", IsActive = true },
            };
            foreach (var s in supplierSeeds)
            {
                if (!db.Suppliers.Any(x => x.SupplierName == s.SupplierName)) db.Suppliers.Add(s);
            }
            db.SaveChanges();

            var products = new[]
            {
                new { Name = "Ethiopian Coffee Beans", Sku = "CF-001", Cat = "Beverages", Cost = 420m, Price = 650m, Stock = 34, Reorder = 10 },
                new { Name = "Sunflower Oil 1L", Sku = "OL-002", Cat = "Pantry", Cost = 220m, Price = 295m, Stock = 4, Reorder = 8 },
                new { Name = "Teff Flour 5kg", Sku = "FL-003", Cat = "Pantry", Cost = 640m, Price = 850m, Stock = 16, Reorder = 5 },
                new { Name = "Bottled Water 1L", Sku = "BV-004", Cat = "Beverages", Cost = 20m, Price = 35m, Stock = 72, Reorder = 20 },
                new { Name = "Laundry Detergent", Sku = "HH-005", Cat = "Household", Cost = 110m, Price = 155m, Stock = 3, Reorder = 6 },
                new { Name = "White Sugar 1kg", Sku = "PN-006", Cat = "Pantry", Cost = 95m, Price = 125m, Stock = 5, Reorder = 10 },
            };
            foreach (var pd in products)
            {
                if (!categories.TryGetValue(pd.Cat, out var catId)) continue;
                if (db.Products.Any(x => x.Sku == pd.Sku)) continue;
                var prod = new Product
                {
                    CategoryId = catId,
                    Sku = pd.Sku,
                    ProductName = pd.Name,
                    Description = pd.Name,
                    CostPrice = pd.Cost,
                    SellingPrice = pd.Price,
                    ReorderLevel = pd.Reorder,
                    IsActive = true,
                };
                db.Products.Add(prod);
                db.SaveChanges();
                if (pd.Stock > 0)
                {
                    db.StockMovements.Add(new StockMovement
                    {
                        ProductId = prod.ProductId,
                        MovementType = "Opening",
                        QuantityChange = pd.Stock,
                        RecordedBy = adminUser.UserId,
                        Reason = "Opening stock"
                    });
                    db.SaveChanges();
                }
            }
        }

        // Sample customers (upsert by phone)
        {
            var customerSeeds = new Customer[]
            {
                new Customer { FullName = "Hana Bekele", Phone = "+251 911 402 180", Email = "hana@example.com", IsActive = true },
                new Customer { FullName = "Samuel Tesfaye", Phone = "+251 911 402 181", Email = "samuel@example.com", IsActive = true },
                new Customer { FullName = "Mekdes Alemu", Phone = "+251 911 402 182", Email = "mekdes@example.com", IsActive = true },
            };
            foreach (var c in customerSeeds)
            {
                if (!db.Customers.Any(x => x.Phone == c.Phone)) db.Customers.Add(c);
            }
            db.SaveChanges();
        }

        // Sample purchase orders (idempotent)
        if (!db.PurchaseOrders.Any())
        {
            var adminUser = db.Users.FirstOrDefault(u => u.Username == "admin");
            if (adminUser != null)
            {
                var suppliers = db.Suppliers.ToDictionary(s => s.SupplierName, s => s.SupplierId);
                var products = db.Products.ToDictionary(p => p.Sku, p => p.ProductId);
                var costBySku = db.Products.ToDictionary(p => p.Sku, p => p.CostPrice);

                if (suppliers.TryGetValue("Addis Wholesale Trading", out var sup1))
                {
                    var po1 = new PurchaseOrder
                    {
                        SupplierId = sup1,
                        CreatedBy = adminUser.UserId,
                        OrderNumber = "PO-SAMPLE-001",
                        OrderStatus = "Draft",
                        ExpectedDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7)),
                        Notes = "Monthly restock",
                    };
                    db.PurchaseOrders.Add(po1);
                    db.SaveChanges();
                    foreach (var (sku, qty) in new[] { ("OL-002", 20), ("PN-006", 30) })
                    {
                        if (!products.TryGetValue(sku, out var pid)) continue;
                        db.PurchaseOrderItems.Add(new PurchaseOrderItem
                        {
                            PurchaseOrderId = po1.PurchaseOrderId,
                            ProductId = pid,
                            QuantityOrdered = qty,
                            UnitCost = costBySku[sku],
                            LineTotal = qty * costBySku[sku],
                        });
                    }
                    db.SaveChanges();
                }

                if (suppliers.TryGetValue("Ethio Coffee Exporters", out var sup2))
                {
                    var po2 = new PurchaseOrder
                    {
                        SupplierId = sup2,
                        CreatedBy = adminUser.UserId,
                        OrderNumber = "PO-SAMPLE-002",
                        OrderStatus = "Ordered",
                        ExpectedDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(14)),
                        Notes = "Coffee and flour restock",
                    };
                    db.PurchaseOrders.Add(po2);
                    db.SaveChanges();
                    foreach (var (sku, qty) in new[] { ("CF-001", 15), ("FL-003", 10) })
                    {
                        if (!products.TryGetValue(sku, out var pid)) continue;
                        db.PurchaseOrderItems.Add(new PurchaseOrderItem
                        {
                            PurchaseOrderId = po2.PurchaseOrderId,
                            ProductId = pid,
                            QuantityOrdered = qty,
                            UnitCost = costBySku[sku],
                            LineTotal = qty * costBySku[sku],
                        });
                    }
                    db.SaveChanges();
                }
            }
        }

        // Additional sample purchase order (fully received) - idempotent by order number
    if (!db.PurchaseOrders.Any(p => p.OrderNumber == "PO-SAMPLE-003"))
    {
        var adminUser = db.Users.FirstOrDefault(u => u.Username == "admin");
        var supplier = db.Suppliers.FirstOrDefault(s => s.SupplierName == "Ethio Coffee Exporters");
        var product = db.Products.FirstOrDefault(p => p.Sku == "CF-001");
        if (adminUser != null && supplier != null && product != null)
        {
            var po = new PurchaseOrder
            {
                SupplierId = supplier.SupplierId,
                CreatedBy = adminUser.UserId,
                OrderNumber = "PO-SAMPLE-003",
                OrderStatus = "Received",
                OrderDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-2)),
                ExpectedDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(3)),
                Notes = "Sample received purchase order",
            };
            db.PurchaseOrders.Add(po);
            db.SaveChanges();
            var poi = new PurchaseOrderItem
            {
                PurchaseOrderId = po.PurchaseOrderId,
                ProductId = product.ProductId,
                QuantityOrdered = 10,
                UnitCost = product.CostPrice,
                LineTotal = 10 * product.CostPrice,
            };
            db.PurchaseOrderItems.Add(poi);
            db.SaveChanges();
            var receipt = new PurchaseReceipt
            {
                PurchaseOrderId = po.PurchaseOrderId,
                ReceivedBy = adminUser.UserId,
                ReceiptNumber = "PR-SAMPLE-003",
                Notes = "Fully received (sample)",
            };
            db.PurchaseReceipts.Add(receipt);
            db.SaveChanges();
            db.PurchaseReceiptItems.Add(new PurchaseReceiptItem
            {
                PurchaseReceiptId = receipt.PurchaseReceiptId,
                PurchaseOrderItemId = poi.PurchaseOrderItemId,
                QuantityReceived = 10,
                UnitCost = product.CostPrice,
            });
            db.StockMovements.Add(new StockMovement
            {
                ProductId = product.ProductId,
                MovementType = "Purchase",
                QuantityChange = 10,
                ReferenceType = "PurchaseReceipt",
                ReferenceId = receipt.PurchaseReceiptId,
                RecordedBy = adminUser.UserId,
                Reason = "Purchase received (sample)",
            });
            db.SaveChanges();
        }
    }
    }
}
