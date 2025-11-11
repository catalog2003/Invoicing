using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Invoicing.Entity;

public partial class TblInvoice
{
   
    public int Id { get; set; }

  
    public int CompanyId { get; set; }

  
    public int LabourId { get; set; }

   
    public int TemplateId { get; set; }


  
    public virtual TblTemplate? Template { get; set; }

    public ICollection<TblItem> Items { get; set; } = new List<TblItem>();

    public DateTime? Date { get; set; }


    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public virtual TblCompany? Company { get; set; }

    public virtual TblLabour? Labour { get; set; }


}
