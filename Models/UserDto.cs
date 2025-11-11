using System.ComponentModel.DataAnnotations.Schema;

namespace Invoicing.Models
{
    public class UserDto
    {
        public int Id { get; set; }

        public int RoleId { get; set; }

        public string Name { get; set; } = null!;

        public string? Email { get; set; }

        public string? Password { get; set; }

        public string? ContactNo { get; set; }

        public string? Address { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        [NotMapped]
        public string? CreatedByName { get; set; }

        [NotMapped]
        public string? UpdatedByName { get; set; }

        [NotMapped]
        public string? RoleName { get; set; }
    }
}
