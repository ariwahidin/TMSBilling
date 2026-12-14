using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TMSBilling.Models.Invoicing;

[Table("TRC_INVOICE_H")]
public class InvoiceHeader {
 [Key] public long Id {get;set;} [Required,MaxLength(50)] public string InvoiceNo {get;set;}=""; [Required,MaxLength(2)] public string InvoiceType {get;set;}="AR";
 [Required,MaxLength(100)] public string PartyCode {get;set;}=""; [Required,MaxLength(200)] public string PartyName {get;set;}=""; public DateTime InvoiceDate {get;set;}=DateTime.Today; public DateTime? PeriodStart {get;set;} public DateTime? PeriodEnd {get;set;} [Required,MaxLength(10)] public string Currency {get;set;}="IDR";
 [Column(TypeName="decimal(19,4)")] public decimal Subtotal {get;set;} [Column(TypeName="decimal(19,4)")] public decimal DiscountAmount {get;set;} [Column(TypeName="decimal(19,4)")] public decimal TaxAmount {get;set;} [Column(TypeName="decimal(19,4)")] public decimal GrandTotal {get;set;}
 [Required,MaxLength(20)] public string Status {get;set;}="DRAFT"; [MaxLength(1000)] public string? Notes {get;set;} public DateTime? PostedAt {get;set;} [MaxLength(100)] public string? PostedBy {get;set;} public DateTime? VoidedAt {get;set;} [MaxLength(100)] public string? VoidedBy {get;set;} [MaxLength(500)] public string? VoidReason {get;set;} public DateTime CreatedAt {get;set;} [Required,MaxLength(100)] public string CreatedBy {get;set;}=""; public DateTime? UpdatedAt {get;set;} [MaxLength(100)] public string? UpdatedBy {get;set;} [Timestamp] public byte[]? RowVersion {get;set;}
 public ICollection<InvoiceDetail> Details {get;set;}=new List<InvoiceDetail>();
}
[Table("TRC_INVOICE_D")]
public class InvoiceDetail { [Key] public long Id {get;set;} public long InvoiceId {get;set;} public int LineNo {get;set;} [Required,MaxLength(500)] public string Description {get;set;}=""; [Column(TypeName="decimal(18,4)")] public decimal Quantity {get;set;} [MaxLength(30)] public string? Uom {get;set;} [Column(TypeName="decimal(19,4)")] public decimal UnitPrice {get;set;} [Column(TypeName="decimal(19,4)")] public decimal DiscountAmount {get;set;} [Column(TypeName="decimal(19,4)")] public decimal TaxAmount {get;set;} [Column(TypeName="decimal(19,4)")] public decimal LineTotal {get;set;} public InvoiceHeader? Invoice {get;set;} public ICollection<InvoiceSource> Sources {get;set;}=new List<InvoiceSource>(); }
[Table("TRC_INVOICE_SOURCE")]
public class InvoiceSource { 
    [Key] public long Id {get;set;} 
    public long InvoiceDetailId {get;set;} 
    [Required,MaxLength(2)] 
    public string InvoiceType {get;set;}="AR"; 
    [Required,MaxLength(20)] 
    public string SourceType {get;set;}="JOB"; 
    [Required,MaxLength(100)] 
    public string SourceKey {get;set;}=""; 
    [MaxLength(100)] public string? SourceReference {get;set;} 
    public DateTime? SourceDate {get;set;} 
    public DateTime CreatedAt {get;set;} 
    public InvoiceDetail? InvoiceDetail {get;set;}
    public bool IsClaimed { get; set; } = true;
}

[Table("TRC_INVOICE_SEQUENCE")]
public class InvoiceNumberSequence { [Key] public int Id {get;set;} [Required,MaxLength(2)] public string InvoiceType {get;set;}="AR"; public int InvoiceYear {get;set;} public int LastNumber {get;set;} }

[Table("TRC_PAYMENT_SEQUENCE")]
public class PaymentNumberSequence
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(2)]
    public string InvoiceType { get; set; } = "AR";

    public int InvoiceYear { get; set; }

    public int LastNumber { get; set; }
}