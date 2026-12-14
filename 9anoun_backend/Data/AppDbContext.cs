using _9anoun_backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _9anoun_backend.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<LawyerProfile> LawyerProfiles => Set<LawyerProfile>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<LawyerProfile>(e =>
            {
                e.HasIndex(l => l.BarNumber).IsUnique();
                e.Property(l => l.BarNumber).HasMaxLength(50);
                e.HasOne(l => l.User)
                 .WithOne(u => u.LawyerProfile)
                 .HasForeignKey<LawyerProfile>(l => l.UserId);
            });
        }
    }
}
