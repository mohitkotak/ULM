using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LM.Core.Entities
{
    [Table("tbl_logs")]
    public class LogEntry
    {
        [Key]
        public Guid LogId { get; set; }

        [MaxLength(50)]
        public string? IPAddress { get; set; }

        public string? OldChange { get; set; }
        public string? NewChange { get; set; }

        [MaxLength(50)]
        public string? Action { get; set; }

        [MaxLength(200)]
        public string? ActionBy { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}