using Microsoft.EntityFrameworkCore;
using WordBuddy.Models;

namespace WordBuddy.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Word> Words { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Word>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.OriginalWord);
            entity.HasIndex(e => e.Language);
            entity.HasIndex(e => e.CreatedAt);
        });
    }
}