using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LM.Core.Entities;

namespace LM.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<LicenseDetails> LicenseDetails { get; set; } = null!;
        public DbSet<LogEntry> Logs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<LicenseDetails>()
                .HasIndex(l => l.EmailAddress);

            builder.Entity<LicenseDetails>()
                .HasIndex(l => l.MachineKey)
                .IsUnique();

            builder.Entity<ApplicationUser>()
                .HasIndex(u => u.Email).IsUnique(false);

            builder.Entity<LogEntry>()
                .Property(l => l.CreatedDate)
                .HasDefaultValueSql("getutcdate()");

            // Soft delete global filters
            builder.Entity<LicenseDetails>().HasQueryFilter(l => !l.IsDeleted);
            builder.Entity<LogEntry>().HasQueryFilter(l => !l.IsDeleted);

        }
    }
}