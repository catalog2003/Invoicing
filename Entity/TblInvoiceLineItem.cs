using System;
using System.Collections.Generic;

namespace Invoicing.Entity;

public partial class TblInvoiceLineItem
{
    public int Id { get; set; }

    public int? ItemId { get; set; }

    public double? Measurment { get; set; }

    public double? PricePerSq { get; set; }

    public double? RountOff { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public int? InvoiceId { get; set; }

    public virtual TblInvoice? Invoice { get; set; }

    public virtual TblItem? Item { get; set; }
}
