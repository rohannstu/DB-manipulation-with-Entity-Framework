using Microsoft.EntityFrameworkCore;
using LibrayAPI.Models;

namespace LibrayAPI.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Book configuration
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(b => b.Author)
                .IsRequired();

            entity.Property(b => b.ISBN)
                .IsRequired();

            entity.HasIndex(b => b.ISBN)
                .IsUnique();
        });

        // Member configuration
        modelBuilder.Entity<Member>(entity =>
        {
            entity.Property(m => m.FullName)
                .IsRequired();

            entity.Property(m => m.Email)
                .IsRequired()
                .HasMaxLength(200);

            entity.HasIndex(m => m.Email)
                .IsUnique();

            entity.Property(m => m.IsActive)
                .HasDefaultValue(true);

            // Global query filter for active members only
            entity.HasQueryFilter(m => m.IsActive);
        });

        // Loan configuration
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.Property(l => l.BorrowedAt)
                .IsRequired();

            entity.Property(l => l.DueDate)
                .IsRequired();

            entity.HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            // Add query filter to only show loans for active members
            entity.HasQueryFilter(l => l.Member != null && l.Member.IsActive);
        });

        // AuditLog configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(a => a.EntityName)
                .IsRequired();

            entity.Property(a => a.Action)
                .IsRequired();

            entity.Property(a => a.OccurredAt)
                .IsRequired();
        });
    }
}
