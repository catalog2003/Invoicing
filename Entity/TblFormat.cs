using System;
using System.Collections.Generic;

namespace Invoicing.Entity;

public partial class TblFormat
{
    public int Id { get; set; }

    public string? FormatName { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual ICollection<TblLabour> TblLabours { get; set; } = new List<TblLabour>();
}
