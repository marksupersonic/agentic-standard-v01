using MakBot.AgentRegistry.Application;
using MakBot.AgentRegistry.Domain;
using MakBot.AgentRegistry.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MakBot.AgentRegistry.Domain.Tests;

public sealed class PostgreSqlIntegrationTests
{
    [SkippableFact]
    public async Task Repository_round_trips_agent_against_postgresql()
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__AgentRegistry");
        Skip.If(string.IsNullOrWhiteSpace(connectionString), "ConnectionStrings__AgentRegistry is not configured.");

        var options = new DbContextOptionsBuilder<AgentRegistryDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using var dbContext = new AgentRegistryDbContext(options);
        await dbContext.Database.MigrateAsync();
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        var repository = new PostgreSqlAgentRepository(dbContext);
        var service = new AgentRegistryService(repository);
        var id = $"integration-{Guid.NewGuid():N}";

        var created = await service.CreateAsync(
            id,
            "Integration Agent",
            "0.1.0",
            "test",
            ["read"],
            new Dictionary<string, IReadOnlyCollection<string>>
            {
                ["read"] = ["specs/**"]
            });

        await service.ActivateAsync(id);
        var loaded = await service.GetAsync(id);

        Assert.Equal(id, created.Id);
        Assert.NotNull(loaded);
        Assert.Equal(AgentStatus.Active, loaded!.Status);

        await transaction.RollbackAsync();
    }
}
