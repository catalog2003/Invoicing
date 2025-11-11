using Invoicing.Entity;

namespace Invoicing.Models
{
    public class ItemDto
    {

        public int Id { get; set; }

        public string? ItemName { get; set; }

        public string Measurement { get; set; }

        public decimal PricePerSqFt { get; set; }

        public decimal Amount { get; set; }

        public decimal TotalAmount { get; set; }



        public bool? IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public int InvoiceId { get; set; }


        public virtual TblInvoice? Invoice { get; set; }

    }
}
