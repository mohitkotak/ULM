using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LM.Core.Entities
{
    public enum LicenseStatus { Pending, Active, Expired, Rejected, Renew, Revoked }
    public enum SubscriptionType { Monthly, Weekly, Quarterly, Yearly, Custom }

    [Table("tbl_license_details")]
    public class LicenseDetails
    {
        [Key]
        public Guid LicenseId { get; set; }

        [MaxLength(100)]
        public string? Fname { get; set; }
        [MaxLength(100)]
        public string? Lname { get; set; }

        [Required, MaxLength(200)]
        public string EmailAddress { get; set; } = null!;

        [Required, MaxLength(200)]
        public string MachineKey { get; set; } = null!;

        public LicenseStatus Status { get; set; }
        public SubscriptionType SubscriptionType { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        public DateTime? LastApplicationSync { get; set; }
        [MaxLength(50)]
        public string? AppVersion { get; set; }

        public bool IsInternalUser { get; set; }
        public bool IsDeleted { get; set; }

        // Audit
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}