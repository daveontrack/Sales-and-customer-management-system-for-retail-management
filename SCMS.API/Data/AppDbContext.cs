using Microsoft.EntityFrameworkCore;
using SCMS.API.Models;

namespace SCMS.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
    public DbSet<PurchaseReceipt> PurchaseReceipts => Set<PurchaseReceipt>();
    public DbSet<PurchaseReceiptItem> PurchaseReceiptItems => Set<PurchaseReceiptItem>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<StockReconciliation> StockReconciliations => Set<StockReconciliation>();
    public DbSet<StockReconciliationItem> StockReconciliationItems => Set<StockReconciliationItem>();
    public DbSet<CustomerFeedback> CustomerFeedbacks => Set<CustomerFeedback>();
    public DbSet<FollowUp> FollowUps => Set<FollowUp>();
    public DbSet<LoyaltyDiscount> LoyaltyDiscounts => Set<LoyaltyDiscount>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Table names
        modelBuilder.Entity<Role>().ToTable("Roles");
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<AuditLog>().ToTable("AuditLogs");
        modelBuilder.Entity<Category>().ToTable("Categories");
        modelBuilder.Entity<Product>().ToTable("Products");
        modelBuilder.Entity<Customer>().ToTable("Customers");
        modelBuilder.Entity<Supplier>().ToTable("Suppliers");
        modelBuilder.Entity<Sale>().ToTable("Sales");
        modelBuilder.Entity<SaleItem>().ToTable("SaleItems");
        modelBuilder.Entity<Payment>().ToTable("Payments");
        modelBuilder.Entity<PurchaseOrder>().ToTable("PurchaseOrders");
        modelBuilder.Entity<PurchaseOrderItem>().ToTable("PurchaseOrderItems");
        modelBuilder.Entity<PurchaseReceipt>().ToTable("PurchaseReceipts");
        modelBuilder.Entity<PurchaseReceiptItem>().ToTable("PurchaseReceiptItems");
        modelBuilder.Entity<StockMovement>().ToTable("StockMovements");
        modelBuilder.Entity<StockReconciliation>().ToTable("StockReconciliations");
        modelBuilder.Entity<StockReconciliationItem>().ToTable("StockReconciliationItems");
        modelBuilder.Entity<CustomerFeedback>().ToTable("CustomerFeedback");
        modelBuilder.Entity<FollowUp>().ToTable("FollowUps");
        modelBuilder.Entity<LoyaltyDiscount>().ToTable("LoyaltyDiscounts");

        // Unique indexes
        modelBuilder.Entity<Role>().HasIndex(r => r.RoleName).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Phone).IsUnique().HasFilter("\"Phone\" IS NOT NULL");
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique().HasFilter("\"Email\" IS NOT NULL");
        modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        modelBuilder.Entity<Customer>().HasIndex(c => c.Phone).IsUnique().HasFilter("\"Phone\" IS NOT NULL");
        modelBuilder.Entity<Sale>().HasIndex(s => s.SaleNumber).IsUnique();
        modelBuilder.Entity<PurchaseOrder>().HasIndex(p => p.OrderNumber).IsUnique();
        modelBuilder.Entity<PurchaseReceipt>().HasIndex(r => r.ReceiptNumber).IsUnique();

        // Precision
        foreach (var et in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var prop in et.GetProperties())
            {
                if (prop.ClrType == typeof(decimal))
                {
                    prop.SetPrecision(12);
                    prop.SetScale(2);
                }
            }
        }

        // FKs
        modelBuilder.Entity<User>().HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(u => u.RoleId);
        modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId);
        modelBuilder.Entity<Sale>().HasOne(s => s.Customer).WithMany(c => c.Sales).HasForeignKey(s => s.CustomerId);
        modelBuilder.Entity<Sale>().HasOne(s => s.Cashier).WithMany(u => u.Sales).HasForeignKey(s => s.CashierId);
        modelBuilder.Entity<Sale>().HasOne(s => s.LoyaltyDiscount).WithMany(d => d.Sales).HasForeignKey(s => s.LoyaltyDiscountId);
        modelBuilder.Entity<SaleItem>().HasOne(i => i.Sale).WithMany(s => s.SaleItems).HasForeignKey(i => i.SaleId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<SaleItem>().HasOne(i => i.Product).WithMany(p => p.SaleItems).HasForeignKey(i => i.ProductId);
        modelBuilder.Entity<Payment>().HasOne(p => p.Sale).WithMany(s => s.Payments).HasForeignKey(p => p.SaleId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Payment>().HasOne(p => p.RecordedByUser).WithMany().HasForeignKey(p => p.RecordedBy);
        modelBuilder.Entity<PurchaseOrder>().HasOne(p => p.Supplier).WithMany(s => s.PurchaseOrders).HasForeignKey(p => p.SupplierId);
        modelBuilder.Entity<PurchaseOrder>().HasOne(p => p.CreatedByUser).WithMany(u => u.PurchaseOrders).HasForeignKey(p => p.CreatedBy);
        modelBuilder.Entity<PurchaseOrderItem>().HasOne(i => i.PurchaseOrder).WithMany(p => p.Items).HasForeignKey(i => i.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<PurchaseOrderItem>().HasOne(i => i.Product).WithMany(p => p.PurchaseOrderItems).HasForeignKey(i => i.ProductId);
        modelBuilder.Entity<PurchaseReceipt>().HasOne(r => r.PurchaseOrder).WithMany(p => p.Receipts).HasForeignKey(r => r.PurchaseOrderId);
        modelBuilder.Entity<PurchaseReceipt>().HasOne(r => r.ReceivedByUser).WithMany().HasForeignKey(r => r.ReceivedBy);
        modelBuilder.Entity<PurchaseReceiptItem>().HasOne(i => i.PurchaseReceipt).WithMany(r => r.Items).HasForeignKey(i => i.PurchaseReceiptId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<PurchaseReceiptItem>().HasOne(i => i.PurchaseOrderItem).WithMany(o => o.ReceiptItems).HasForeignKey(i => i.PurchaseOrderItemId);
        modelBuilder.Entity<StockMovement>().HasOne(m => m.Product).WithMany(p => p.StockMovements).HasForeignKey(m => m.ProductId);
        modelBuilder.Entity<StockMovement>().HasOne(m => m.RecordedByUser).WithMany(u => u.StockMovements).HasForeignKey(m => m.RecordedBy);
        modelBuilder.Entity<StockReconciliation>().HasOne(r => r.CountedByUser).WithMany(u => u.StockReconciliations).HasForeignKey(r => r.CountedBy);
        modelBuilder.Entity<StockReconciliationItem>().HasOne(i => i.Reconciliation).WithMany(r => r.Items).HasForeignKey(i => i.ReconciliationId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<StockReconciliationItem>().HasOne(i => i.Product).WithMany(p => p.StockReconciliationItems).HasForeignKey(i => i.ProductId);
        modelBuilder.Entity<CustomerFeedback>().HasOne(f => f.Customer).WithMany(c => c.Feedbacks).HasForeignKey(f => f.CustomerId);
        modelBuilder.Entity<CustomerFeedback>().HasOne(f => f.RecordedByUser).WithMany(u => u.CustomerFeedbacks).HasForeignKey(f => f.RecordedBy);
        modelBuilder.Entity<FollowUp>().HasOne(f => f.Customer).WithMany(c => c.FollowUps).HasForeignKey(f => f.CustomerId);
        modelBuilder.Entity<FollowUp>().HasOne(f => f.AssignedToUser).WithMany(u => u.FollowUpsAssigned).HasForeignKey(f => f.AssignedTo);
        modelBuilder.Entity<FollowUp>().HasOne(f => f.CreatedByUser).WithMany(u => u.FollowUpsCreated).HasForeignKey(f => f.CreatedBy);
        modelBuilder.Entity<LoyaltyDiscount>().HasOne(d => d.Customer).WithMany(c => c.LoyaltyDiscounts).HasForeignKey(d => d.CustomerId);
        modelBuilder.Entity<AuditLog>().HasOne(a => a.ActorUser).WithMany(u => u.AuditLogs).HasForeignKey(a => a.ActorUserId);

        // timestamptz handled by Npgsql default for DateTime
    }
}
