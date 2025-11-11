using Invoicing.Entity;

namespace Invoicing.Models
{
    public class InvoiceDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public int LabourId { get; set; }
        public int TemplateId { get; set; }

        public virtual TemplateDto? Template { get; set; }
        public virtual CompanyDto? Company { get; set; }
        public virtual LabourDto? Labour { get; set; }

        public ICollection<ItemDto> tblInvoiceItems { get; set; } = new List<ItemDto>();

        public DateTime? Date { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
