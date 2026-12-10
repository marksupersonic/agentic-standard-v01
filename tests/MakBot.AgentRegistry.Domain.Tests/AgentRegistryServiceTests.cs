using MakBot.AgentRegistry.Application;
using MakBot.AgentRegistry.Domain;

namespace MakBot.AgentRegistry.Domain.Tests;

public sealed class AgentRegistryServiceTests
{
    private static readonly IReadOnlyDictionary<string, IReadOnlyCollection<string>> Permissions =
        new Dictionary<string, IReadOnlyCollection<string>>
        {
            ["read"] = ["specs/**"]
        };

    [Fact]
    public async Task Create_rejects_duplicate_identifier()
    {
        var repository = new InMemoryAgentRepository();
        var service = new AgentRegistryService(repository);
        await service.CreateAsync("architect-agent", "Architect", "0.1.0", "design", ["planning"], Permissions);

        await Assert.ThrowsAsync<AgentAlreadyExistsException>(() =>
            service.CreateAsync("architect-agent", "Architect 2", "0.1.0", "design", ["planning"], Permissions));
    }

    [Fact]
    public async Task Update_changes_authorized_metadata()
    {
        var repository = new InMemoryAgentRepository();
        var service = new AgentRegistryService(repository);
        await service.CreateAsync("qa-agent", "QA", "0.1.0", "testing", ["tests"], Permissions);

        await service.UpdateMetadataAsync("qa-agent", "Quality Assurance", "0.2.0", "verification");
        var updated = await service.GetAsync("qa-agent");

        Assert.NotNull(updated);
        Assert.Equal("Quality Assurance", updated.Name);
        Assert.Equal("0.2.0", updated.Version);
        Assert.Equal("verification", updated.Role);
    }

    [Fact]
    public async Task Deactivate_returns_agent_to_inactive_state()
    {
        var repository = new InMemoryAgentRepository();
        var service = new AgentRegistryService(repository);
        await service.CreateAsync("reviewer-agent", "Reviewer", "0.1.0", "review", ["analysis"], Permissions);

        await service.ActivateAsync("reviewer-agent");
        await service.DeactivateAsync("reviewer-agent");
        var deactivated = await service.GetAsync("reviewer-agent");

        Assert.NotNull(deactivated);
        Assert.Equal(AgentStatus.Inactive, deactivated.Status);
    }

    private sealed class InMemoryAgentRepository : IAgentRepository
    {
        private readonly Dictionary<string, Agent> agents = new(StringComparer.OrdinalIgnoreCase);

        public Task<Agent?> GetAsync(string id, CancellationToken cancellationToken = default) =>
            Task.FromResult(agents.GetValueOrDefault(id));

        public Task<IReadOnlyCollection<Agent>> ListAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyCollection<Agent>>(agents.Values.ToArray());

        public Task AddAsync(Agent agent, CancellationToken cancellationToken = default)
        {
            agents.Add(agent.Id, agent);
            return Task.CompletedTask;
        }

        public Task SaveAsync(Agent agent, CancellationToken cancellationToken = default)
        {
            agents[agent.Id] = agent;
            return Task.CompletedTask;
        }
    }
}
