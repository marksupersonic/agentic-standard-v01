using MakBot.AgentRegistry.Domain;

namespace MakBot.AgentRegistry.Application;

public interface IAgentRepository
{
    Task<Agent?> GetAsync(string id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Agent>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Agent agent, CancellationToken cancellationToken = default);
    Task SaveAsync(Agent agent, CancellationToken cancellationToken = default);
}

public sealed class AgentRegistryService(IAgentRepository repository, IAgentAuditSink? auditSink = null)
{
    private readonly IAgentAuditSink auditSink = auditSink ?? NullAgentAuditSink.Instance;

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
        await auditSink.RecordAsync(new AgentAuditEvent(agent.Id, "create", agent.Status), cancellationToken);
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
        await auditSink.RecordAsync(new AgentAuditEvent(agent.Id, "update-metadata", agent.Status), cancellationToken);
    }

    public async Task ActivateAsync(string id, CancellationToken cancellationToken = default)
    {
        var agent = await GetRequiredAsync(id, cancellationToken);
        agent.Activate();
        await repository.SaveAsync(agent, cancellationToken);
        await auditSink.RecordAsync(new AgentAuditEvent(agent.Id, "activate", agent.Status), cancellationToken);
    }

    public async Task DeactivateAsync(string id, CancellationToken cancellationToken = default)
    {
        var agent = await GetRequiredAsync(id, cancellationToken);
        agent.Deactivate();
        await repository.SaveAsync(agent, cancellationToken);
        await auditSink.RecordAsync(new AgentAuditEvent(agent.Id, "deactivate", agent.Status), cancellationToken);
    }

    private async Task<Agent> GetRequiredAsync(string id, CancellationToken cancellationToken)
    {
        return await repository.GetAsync(id, cancellationToken)
            ?? throw new AgentNotFoundException(id);
    }
}

public interface IAgentAuditSink
{
    Task RecordAsync(AgentAuditEvent auditEvent, CancellationToken cancellationToken = default);
}

public sealed record AgentAuditEvent(string AgentId, string Operation, AgentStatus Status, DateTimeOffset? OccurredAtUtc = null)
{
    public DateTimeOffset TimestampUtc { get; } = OccurredAtUtc ?? DateTimeOffset.UtcNow;
}

public sealed class NullAgentAuditSink : IAgentAuditSink
{
    public static NullAgentAuditSink Instance { get; } = new();

    public Task RecordAsync(AgentAuditEvent auditEvent, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}

public sealed class AgentAlreadyExistsException(string id)
    : Exception($"Agent '{id}' already exists.");

public sealed class AgentNotFoundException(string id)
    : Exception($"Agent '{id}' was not found.");
