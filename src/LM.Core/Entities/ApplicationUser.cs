using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace LM.Core.Entities
{
    public enum RoleType { SuperAdmin, Admin }

    public class ApplicationUser : IdentityUser
    {
        [MaxLength(100)]
        public string? Fname { get; set; }
        [MaxLength(100)]
        public string? Lname { get; set; }

        [NotMapped]
        public string? EmailAddress => Email;

        public RoleType Role { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}