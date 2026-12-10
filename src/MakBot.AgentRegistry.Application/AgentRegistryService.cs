using MakBot.AgentRegistry.Domain;

namespace MakBot.AgentRegistry.Application;

public interface IAgentRepository
{
    Task<Agent?> GetAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Agent>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Agent agent, CancellationToken cancellationToken = default);
    Task SaveAsync(Agent agent, CancellationToken cancellationToken = default);
}

public sealed class AgentRegistryService(IAgentRepository repository)
{
    public async Task<Agent> CreateAsync(
        string id,
        string name,
        string version,
        string role,
        IEnumerable<string> capabilities,
        IReadOnlyDictionary<string, IReadOnlyCollection<string>> permissions,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(repository);
        if (await repository.GetAsync(id, cancellationToken) is not null)
        {
            throw new AgentAlreadyExistsException(id);
        }

        var agent = Agent.Create(id, name, version, role, capabilities, permissions);
        await repository.AddAsync(agent, cancellationToken);
        return agent;
    }

    public Task<Agent?> GetAsync(string id, CancellationToken cancellationToken = default) =>
        repository.GetAsync(id, cancellationToken);

    public Task<IReadOnlyCollection<Agent>> ListAsync(CancellationToken cancellationToken = default) =>
        repository.ListAsync(cancellationToken);

    public async Task UpdateMetadataAsync(
        string id,
        string name,
        string version,
        string role,
        CancellationToken cancellationToken = default)
    {
        var agent = await GetRequiredAsync(id, cancellationToken);
        agent.UpdateMetadata(name, version, role);
        await repository.SaveAsync(agent, cancellationToken);
    }

    public async Task ActivateAsync(string id, CancellationToken cancellationToken = default)
    {
        var agent = await GetRequiredAsync(id, cancellationToken);
        agent.Activate();
        await repository.SaveAsync(agent, cancellationToken);
    }

    public async Task DeactivateAsync(string id, CancellationToken cancellationToken = default)
    {
        var agent = await GetRequiredAsync(id, cancellationToken);
        agent.Deactivate();
        await repository.SaveAsync(agent, cancellationToken);
    }

    private async Task<Agent> GetRequiredAsync(string id, CancellationToken cancellationToken)
    {
        return await repository.GetAsync(id, cancellationToken)
            ?? throw new AgentNotFoundException(id);
    }
}

public sealed class AgentAlreadyExistsException(string id)
    : Exception($"Agent '{id}' already exists.");

public sealed class AgentNotFoundException(string id)
    : Exception($"Agent '{id}' was not found.");
