using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace Invoicing.Entity
{
    public partial class TblTemplate
    {

        public string? TemplateName { get; set; }
    
        public int Id { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public virtual ICollection<TblInvoice> TblInvoices { get; set; } = new List<TblInvoice>();

    }

}

