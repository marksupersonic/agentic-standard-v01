using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MakBot.AgentRegistry.Infrastructure;

public sealed class AgentRegistryDesignTimeFactory : IDesignTimeDbContextFactory<AgentRegistryDbContext>
{
    public AgentRegistryDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__AgentRegistry")
            ?? "Host=localhost;Database=makbot_agent_registry";

        var options = new DbContextOptionsBuilder<AgentRegistryDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AgentRegistryDbContext(options);
    }
}
