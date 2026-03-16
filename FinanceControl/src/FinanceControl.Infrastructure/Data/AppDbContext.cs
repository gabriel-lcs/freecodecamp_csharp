using FinanceControl.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Transaction Configuration
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            
            entity.Property(t => t.Description)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(t => t.Amount)
                .IsRequired()
                .HasPrecision(18, 2);

            entity.Property(t => t.Date)
                .IsRequired();

            entity.Property(t => t.Type)
                .IsRequired()
                .HasConversion<int>();

            entity.Property(t => t.CreatedAt)
                .IsRequired();

            entity.HasOne(t => t.Category)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(t => t.Date);
            entity.HasIndex(t => t.Type);
        });

        // Category Configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.Description)
                .HasMaxLength(500);

            entity.Property(c => c.Color)
                .HasMaxLength(7);

            entity.Property(c => c.CreatedAt)
                .IsRequired();

            entity.HasIndex(c => c.Name)
                .IsUnique();
        });

        // Seed Data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var categories = new[]
        {
            new { Id = Guid.NewGuid(), Name = "Alimentação", Description = "Gastos com alimentação", Color = "#FF6B6B", CreatedAt = DateTime.UtcNow },
            new { Id = Guid.NewGuid(), Name = "Transporte", Description = "Gastos com transporte", Color = "#4ECDC4", CreatedAt = DateTime.UtcNow },
            new { Id = Guid.NewGuid(), Name = "Moradia", Description = "Gastos com moradia", Color = "#45B7D1", CreatedAt = DateTime.UtcNow },
            new { Id = Guid.NewGuid(), Name = "Salário", Description = "Receitas de salário", Color = "#96CEB4", CreatedAt = DateTime.UtcNow },
            new { Id = Guid.NewGuid(), Name = "Investimentos", Description = "Receitas de investimentos", Color = "#FFEAA7", CreatedAt = DateTime.UtcNow }
        };

        modelBuilder.Entity<Category>().HasData(categories);
    }
}