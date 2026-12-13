using Microsoft.EntityFrameworkCore;
using WordDiary.Models;

namespace WordDiary.Data;

public class AppDbContext : DbContext
{
    public DbSet<WordCard> Words => Set<WordCard>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=words.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WordCard>(entity =>
        {
            entity.ToTable("Words");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ForeignWord)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Translation)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(e => e.Example)
                .HasMaxLength(500);
            entity.Property(e => e.IsLearned)
                .HasDefaultValue(false);
        });
    }
}
