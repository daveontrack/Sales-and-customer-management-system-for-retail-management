using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMS.API.Models;

public class Role
{
    [Key] public Guid RoleId { get; set; } = Guid.NewGuid();
    [Required, MaxLength(30)] public string RoleName { get; set; } = string.Empty;
    [MaxLength(255)] public string? Description { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
}

public class User
{
    [Key] public Guid UserId { get; set; } = Guid.NewGuid();
    public Guid RoleId { get; set; }
    [Required, MaxLength(80)] public string Username { get; set; } = string.Empty;
    [Required] public string PasswordHash { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string FullName { get; set; } = string.Empty;
    [MaxLength(30)] public string? Phone { get; set; }
    [MaxLength(150)] public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Role? Role { get; set; }
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public ICollection<StockReconciliation> StockReconciliations { get; set; } = new List<StockReconciliation>();
    public ICollection<CustomerFeedback> CustomerFeedbacks { get; set; } = new List<CustomerFeedback>();
    public ICollection<FollowUp> FollowUpsCreated { get; set; } = new List<FollowUp>();
    public ICollection<FollowUp> FollowUpsAssigned { get; set; } = new List<FollowUp>();
}

public class AuditLog
{
    [Key] public Guid AuditLogId { get; set; } = Guid.NewGuid();
    public Guid? ActorUserId { get; set; }
    [Required, MaxLength(60)] public string Action { get; set; } = string.Empty;
    [Required, MaxLength(80)] public string EntityName { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public User? ActorUser { get; set; }
}

public class Category
{
    [Key] public Guid CategoryId { get; set; } = Guid.NewGuid();
    [Required, MaxLength(100)] public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

public class Product
{
    [Key] public Guid ProductId { get; set; } = Guid.NewGuid();
    public Guid CategoryId { get; set; }
    [Required, MaxLength(60)] public string Sku { get; set; } = string.Empty;
    [Required, MaxLength(160)] public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Column(TypeName = "numeric(12,2)")] public decimal CostPrice { get; set; }
    [Column(TypeName = "numeric(12,2)")] public decimal SellingPrice { get; set; }
    public int ReorderLevel { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Category? Category { get; set; }
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    public ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    public ICollection<StockReconciliationItem> StockReconciliationItems { get; set; } = new List<StockReconciliationItem>();
}

public class Customer
{
    [Key] public Guid CustomerId { get; set; } = Guid.NewGuid();
    [Required, MaxLength(150)] public string FullName { get; set; } = string.Empty;
    [MaxLength(30)] public string? Phone { get; set; }
    [MaxLength(150)] public string? Email { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    public ICollection<CustomerFeedback> Feedbacks { get; set; } = new List<CustomerFeedback>();
    public ICollection<FollowUp> FollowUps { get; set; } = new List<FollowUp>();
    public ICollection<LoyaltyDiscount> LoyaltyDiscounts { get; set; } = new List<LoyaltyDiscount>();
}

public class Supplier
{
    [Key] public Guid SupplierId { get; set; } = Guid.NewGuid();
    [Required, MaxLength(160)] public string SupplierName { get; set; } = string.Empty;
    [MaxLength(150)] public string? ContactPerson { get; set; }
    [MaxLength(30)] public string? Phone { get; set; }
    [MaxLength(150)] public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
}

public class Sale
{
    [Key] public Guid SaleId { get; set; } = Guid.NewGuid();
    public Guid? CustomerId { get; set; }
    public Guid CashierId { get; set; }
    public Guid? LoyaltyDiscountId { get; set; }
    [Required, MaxLength(40)] public string SaleNumber { get; set; } = string.Empty;
    [MaxLength(20)] public string SaleStatus { get; set; } = "Draft";
    [Column(TypeName = "numeric(12,2)")] public decimal Subtotal { get; set; } = 0;
    [Column(TypeName = "numeric(12,2)")] public decimal DiscountAmount { get; set; } = 0;
    [Column(TypeName = "numeric(12,2)")] public decimal TotalAmount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public Customer? Customer { get; set; }
    public User? Cashier { get; set; }
    public LoyaltyDiscount? LoyaltyDiscount { get; set; }
    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public class SaleItem
{
    [Key] public Guid SaleItemId { get; set; } = Guid.NewGuid();
    public Guid SaleId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    [Column(TypeName = "numeric(12,2)")] public decimal UnitPrice { get; set; }
    [Column(TypeName = "numeric(12,2)")] public decimal LineTotal { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Sale? Sale { get; set; }
    public Product? Product { get; set; }
}

public class Payment
{
    [Key] public Guid PaymentId { get; set; } = Guid.NewGuid();
    public Guid SaleId { get; set; }
    [Required, MaxLength(30)] public string PaymentMethod { get; set; } = string.Empty;
    [Column(TypeName = "numeric(12,2)")] public decimal Amount { get; set; }
    [MaxLength(20)] public string PaymentStatus { get; set; } = "Recorded";
    [MaxLength(100)] public string? ReferenceNumber { get; set; }
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    public Guid RecordedBy { get; set; }
    public string? Notes { get; set; }
    public Sale? Sale { get; set; }
    public User? RecordedByUser { get; set; }
}

public class PurchaseOrder
{
    [Key] public Guid PurchaseOrderId { get; set; } = Guid.NewGuid();
    public Guid SupplierId { get; set; }
    public Guid CreatedBy { get; set; }
    [Required, MaxLength(40)] public string OrderNumber { get; set; } = string.Empty;
    [MaxLength(20)] public string OrderStatus { get; set; } = "Draft";
    public DateOnly OrderDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? ExpectedDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Supplier? Supplier { get; set; }
    public User? CreatedByUser { get; set; }
    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    public ICollection<PurchaseReceipt> Receipts { get; set; } = new List<PurchaseReceipt>();
}

public class PurchaseOrderItem
{
    [Key] public Guid PurchaseOrderItemId { get; set; } = Guid.NewGuid();
    public Guid PurchaseOrderId { get; set; }
    public Guid ProductId { get; set; }
    public int QuantityOrdered { get; set; }
    [Column(TypeName = "numeric(12,2)")] public decimal UnitCost { get; set; }
    [Column(TypeName = "numeric(12,2)")] public decimal LineTotal { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public PurchaseOrder? PurchaseOrder { get; set; }
    public Product? Product { get; set; }
    public ICollection<PurchaseReceiptItem> ReceiptItems { get; set; } = new List<PurchaseReceiptItem>();
}

public class PurchaseReceipt
{
    [Key] public Guid PurchaseReceiptId { get; set; } = Guid.NewGuid();
    public Guid PurchaseOrderId { get; set; }
    public Guid ReceivedBy { get; set; }
    [Required, MaxLength(40)] public string ReceiptNumber { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public string? Notes { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }
    public User? ReceivedByUser { get; set; }
    public ICollection<PurchaseReceiptItem> Items { get; set; } = new List<PurchaseReceiptItem>();
}

public class PurchaseReceiptItem
{
    [Key] public Guid PurchaseReceiptItemId { get; set; } = Guid.NewGuid();
    public Guid PurchaseReceiptId { get; set; }
    public Guid PurchaseOrderItemId { get; set; }
    public int QuantityReceived { get; set; }
    [Column(TypeName = "numeric(12,2)")] public decimal UnitCost { get; set; }
    public PurchaseReceipt? PurchaseReceipt { get; set; }
    public PurchaseOrderItem? PurchaseOrderItem { get; set; }
}

public class StockMovement
{
    [Key] public Guid StockMovementId { get; set; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    [Required, MaxLength(30)] public string MovementType { get; set; } = string.Empty;
    public int QuantityChange { get; set; }
    [MaxLength(40)] public string? ReferenceType { get; set; }
    public Guid? ReferenceId { get; set; }
    public Guid RecordedBy { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Product? Product { get; set; }
    public User? RecordedByUser { get; set; }
}

public class StockReconciliation
{
    [Key] public Guid ReconciliationId { get; set; } = Guid.NewGuid();
    public Guid CountedBy { get; set; }
    public DateOnly ReconciliationDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    [MaxLength(20)] public string Status { get; set; } = "Draft";
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public User? CountedByUser { get; set; }
    public ICollection<StockReconciliationItem> Items { get; set; } = new List<StockReconciliationItem>();
}

public class StockReconciliationItem
{
    [Key] public Guid ReconciliationItemId { get; set; } = Guid.NewGuid();
    public Guid ReconciliationId { get; set; }
    public Guid ProductId { get; set; }
    public int SystemQuantity { get; set; }
    public int PhysicalQuantity { get; set; }
    public int DifferenceQuantity { get; set; }
    public string? Notes { get; set; }
    public StockReconciliation? Reconciliation { get; set; }
    public Product? Product { get; set; }
}

public class CustomerFeedback
{
    [Key] public Guid FeedbackId { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public Guid RecordedBy { get; set; }
    public int? Rating { get; set; }
    [Required] public string FeedbackText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Customer? Customer { get; set; }
    public User? RecordedByUser { get; set; }
}

public class FollowUp
{
    [Key] public Guid FollowUpId { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public Guid? AssignedTo { get; set; }
    public Guid CreatedBy { get; set; }
    [Required, MaxLength(160)] public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueAt { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "Open";
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Customer? Customer { get; set; }
    public User? AssignedToUser { get; set; }
    public User? CreatedByUser { get; set; }
}

public class LoyaltyDiscount
{
    [Key] public Guid DiscountId { get; set; } = Guid.NewGuid();
    public Guid? CustomerId { get; set; }
    [Required, MaxLength(120)] public string DiscountName { get; set; } = string.Empty;
    [Required, MaxLength(20)] public string DiscountType { get; set; } = "Percentage";
    [Column(TypeName = "numeric(12,2)")] public decimal DiscountValue { get; set; }
    [Column(TypeName = "numeric(12,2)")] public decimal MinimumPurchase { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidUntil { get; set; }
    public Customer? Customer { get; set; }
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
