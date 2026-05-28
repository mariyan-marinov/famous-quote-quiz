using FamousQuoteQuiz.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FamousQuoteQuiz.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<UserGameAnswer> UserGameAnswers => Set<UserGameAnswer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.IsActive);
            entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Role)
                .IsRequired();
        });

        modelBuilder.Entity<Quote>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Author);
            entity.Property(e => e.Text).HasMaxLength(1000).IsRequired();
            entity.Property(e => e.Author).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<UserGameAnswer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SelectedAnswer).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Mode).HasConversion<int>();

            entity.HasOne(e => e.User)
                .WithMany(u => u.GameAnswers)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Quote)
                .WithMany(q => q.GameAnswers)
                .HasForeignKey(e => e.QuoteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.QuoteId);
            entity.HasIndex(e => e.AnsweredAt);
        });

        // Idempotency key store
        modelBuilder.Entity<IdempotencyRecord>(entity =>
        {
            entity.HasKey(e => e.Key);
            entity.Property(e => e.Key).HasMaxLength(256);
            entity.Property(e => e.ResultJson).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
        });
    }
}
