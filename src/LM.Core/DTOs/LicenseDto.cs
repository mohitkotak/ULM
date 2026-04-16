namespace LM.Core.DTOs
{
    public class LicenseDto
    {
        public Guid LicenseId { get; set; }
        public string? Fname { get; set; }
        public string? Lname { get; set; }
        public string EmailAddress { get; set; } = null!;
        public string MachineKey { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string SubscriptionType { get; set; } = null!;
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime? LastApplicationSync { get; set; }
        public string? AppVersion { get; set; }
    }
}