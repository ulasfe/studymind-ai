
using Microsoft.EntityFrameworkCore;
using StudyMind.Domain.Documents.Entities;

namespace StudyMind.Infrastructure.Persistence;

public class StudyMindDbContext : DbContext
{
    public StudyMindDbContext(
        DbContextOptions<StudyMindDbContext> options)
        : base(options)
    {
    }

    public DbSet<Document> Documents => Set<Document>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("Documents");

            entity.HasKey(d => d.Id);

            entity.Property(d => d.FileName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(d => d.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(d => d.SHA256Hash)
                .IsRequired()
                .HasMaxLength(64);

            entity.HasIndex(d => d.SHA256Hash)
                .IsUnique();

            entity.Property(d => d.StorageKey)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(d => d.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.Property(d => d.FileSize)
                .IsRequired();

            entity.Property(d => d.UploadedAt)
                .IsRequired();
        });
    }
}
