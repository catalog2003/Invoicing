using Invoicing.Entity;
using System.ComponentModel.DataAnnotations;

namespace Invoicing.Models
{
    public class LabourDto
    {
            public int Id { get; set; }

            public string? Name { get; set; }

            
            public string? Address { get; set; }

            public string? PAN { get; set; }

         
            public string? MobileNo { get; set; }

            public string? Bank { get; set; }

            public string? AccountNumber { get; set; }

         
            public string? IFSC { get; set; }

        
            public string? Branch { get; set; }

            public bool? IsActive { get; set; }
            public DateTime? CreatedAt { get; set; }
            public int? CreatedBy { get; set; }
            public DateTime? UpdatedAt { get; set; }
            public int? UpdatedBy { get; set; }
        }
    }


