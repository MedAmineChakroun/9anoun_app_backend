using _9anoun_backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace _9anoun_backend.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<LawyerProfile> LawyerProfiles => Set<LawyerProfile>();

        // Ajouts : forum (questions des citoyens, réponses des avocats) et newsletter
        public DbSet<ForumQuestion> ForumQuestions => Set<ForumQuestion>();
        public DbSet<ForumAnswer> ForumAnswers => Set<ForumAnswer>();
        public DbSet<NewsletterSubscriber> NewsletterSubscribers => Set<NewsletterSubscriber>();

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

            // ----- Forum -----
            builder.Entity<ForumQuestion>(e =>
            {
                e.Property(q => q.Title).HasMaxLength(150);
                e.Property(q => q.Body).HasMaxLength(4000);
                e.Property(q => q.Category).HasMaxLength(20);
                e.HasIndex(q => q.CreatedAt);
                e.HasOne(q => q.Author)
                 .WithMany()
                 .HasForeignKey(q => q.AuthorId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<ForumAnswer>(e =>
            {
                e.Property(a => a.Body).HasMaxLength(4000);
                e.HasOne(a => a.Question)
                 .WithMany(q => q.Answers)
                 .HasForeignKey(a => a.QuestionId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(a => a.Lawyer)
                 .WithMany()
                 .HasForeignKey(a => a.LawyerId)
                 .OnDelete(DeleteBehavior.Restrict); // évite les suppressions en cascade multiples (SQL Server)
            });

            // ----- Newsletter -----
            builder.Entity<NewsletterSubscriber>(e =>
            {
                e.HasIndex(s => s.Email).IsUnique();
                e.Property(s => s.Email).HasMaxLength(256);
                e.HasOne(s => s.User)
                 .WithMany()
                 .HasForeignKey(s => s.UserId)
                 .OnDelete(DeleteBehavior.SetNull); // supprimer un compte garde l'abonnement, sans lien
            });
        }
    }
}
