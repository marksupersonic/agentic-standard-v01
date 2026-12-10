using System.Text.Json;
using MakBot.AgentRegistry.Application;
using MakBot.AgentRegistry.Domain;
using Microsoft.EntityFrameworkCore;

namespace MakBot.AgentRegistry.Infrastructure;

public sealed class AgentRegistryDbContext(DbContextOptions<AgentRegistryDbContext> options)
    : DbContext(options)
{
    public DbSet<AgentRecord> Agents => Set<AgentRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var agent = modelBuilder.Entity<AgentRecord>();
        agent.HasKey(record => record.Id);
        agent.Property(record => record.Name).IsRequired().HasMaxLength(200);
        agent.Property(record => record.Version).IsRequired().HasMaxLength(50);
        agent.Property(record => record.Role).IsRequired().HasMaxLength(100);
        agent.Property(record => record.CapabilitiesJson).IsRequired();
        agent.Property(record => record.PermissionsJson).IsRequired();
        agent.Property(record => record.Status).IsRequired();
        agent.Property(record => record.CreatedAtUtc).IsRequired();
        agent.Property(record => record.UpdatedAtUtc).IsRequired();
    }
}

public sealed class AgentRecord
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string CapabilitiesJson { get; set; } = "[]";
    public string PermissionsJson { get; set; } = "{}";
    public AgentStatus Status { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }

    public static AgentRecord FromDomain(Agent agent, DateTimeOffset? createdAtUtc = null) => new()
    {
        Id = agent.Id,
        Name = agent.Name,
        Version = agent.Version,
        Role = agent.Role,
        CapabilitiesJson = JsonSerializer.Serialize(agent.Capabilities),
        PermissionsJson = JsonSerializer.Serialize(agent.Permissions),
        Status = agent.Status,
        CreatedAtUtc = createdAtUtc ?? DateTimeOffset.UtcNow,
        UpdatedAtUtc = DateTimeOffset.UtcNow
    };

    public Agent ToDomain()
    {
        var capabilities = JsonSerializer.Deserialize<string[]>(CapabilitiesJson) ?? [];
        var permissions = JsonSerializer.Deserialize<Dictionary<string, IReadOnlyCollection<string>>>(PermissionsJson)
            ?? new Dictionary<string, IReadOnlyCollection<string>>();
        var agent = Agent.Create(Id, Name, Version, Role, capabilities, permissions);
        if (Status == AgentStatus.Active)
        {
            agent.Activate();
        }

        return agent;
    }
}

public sealed class PostgreSqlAgentRepository(AgentRegistryDbContext dbContext) : IAgentRepository
{
    public async Task<Agent?> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        var record = await dbContext.Agents.AsNoTracking().SingleOrDefaultAsync(
            item => item.Id == id,
            cancellationToken);
        return record?.ToDomain();
    }

    public async Task<IReadOnlyCollection<Agent>> ListAsync(CancellationToken cancellationToken = default)
    {
        var records = await dbContext.Agents.AsNoTracking().OrderBy(item => item.Id).ToListAsync(cancellationToken);
        return records.Select(record => record.ToDomain()).ToArray();
    }

    public async Task AddAsync(Agent agent, CancellationToken cancellationToken = default)
    {
        dbContext.Agents.Add(AgentRecord.FromDomain(agent));
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveAsync(Agent agent, CancellationToken cancellationToken = default)
    {
        var record = await dbContext.Agents.SingleAsync(item => item.Id == agent.Id, cancellationToken);
        var createdAtUtc = record.CreatedAtUtc;
        dbContext.Entry(record).CurrentValues.SetValues(AgentRecord.FromDomain(agent, createdAtUtc));
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
