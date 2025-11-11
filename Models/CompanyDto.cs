using Invoicing.Entity;

public class CompanyDto
{
    public int Id { get; set; }
    public string? CompanyName { get; set; } = string.Empty;
    public string? Project { get; set; } = string.Empty;
    public string? Address { get; set; } = string.Empty;
    public bool? IsActive { get; set; }
    public DateTime? CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }

    // Add this navigation property
    public virtual ICollection<TblInvoice> TblInvoices { get; set; } = new List<TblInvoice>();
}