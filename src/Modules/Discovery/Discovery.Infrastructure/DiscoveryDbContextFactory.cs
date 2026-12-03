using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Platform.Discovery.Infrastructure;

public sealed class DiscoveryDbContextFactory : IDesignTimeDbContextFactory<DiscoveryDbContext>
{
    public DiscoveryDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DiscoveryDbContext>()
            .UseNpgsql("Host=localhost;Database=platform")
            .Options;
        return new DiscoveryDbContext(options);
    }
}
