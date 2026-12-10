using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MakBot.AgentRegistry.Infrastructure;

public sealed class AgentRegistryDesignTimeFactory : IDesignTimeDbContextFactory<AgentRegistryDbContext>
{
    public AgentRegistryDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AgentRegistryDbContext>()
            .UseNpgsql("Host=localhost;Database=makbot_agent_registry")
            .Options;

        return new AgentRegistryDbContext(options);
    }
}
