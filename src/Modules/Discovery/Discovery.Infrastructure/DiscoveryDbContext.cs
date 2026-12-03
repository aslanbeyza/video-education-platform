using Microsoft.EntityFrameworkCore;

namespace Platform.Discovery.Infrastructure;

public sealed class DiscoveryDbContext : DbContext
{
    public DiscoveryDbContext(DbContextOptions<DiscoveryDbContext> options)
        : base(options)
    {
    }

    public DbSet<DiscoveryEntry> Entries => Set<DiscoveryEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entry = modelBuilder.Entity<DiscoveryEntry>();
        entry.ToTable(DiscoveryEntryConfiguration.Table, DiscoveryEntryConfiguration.Schema);
        entry.HasKey(item => item.CourseId);
        entry.Property(item => item.CourseId).HasColumnName("course_id");
        entry.Property(item => item.CourseName).HasColumnName("course_name").IsRequired();
        entry.Property(item => item.CategoryId).HasColumnName("category_id");
        entry.Property(item => item.CategoryName).HasColumnName("category_name").IsRequired();
        entry.Property(item => item.PublishedAt).HasColumnName("published_at");
        entry.Property(item => item.IsListed).HasColumnName("is_listed");
        entry.HasIndex(item => new { item.IsListed, item.CategoryId, item.PublishedAt, item.CourseId });
    }
}
