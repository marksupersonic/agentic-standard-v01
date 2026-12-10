namespace MakBot.AgentRegistry.Domain;

public sealed class Agent
{
    private readonly List<string> _capabilities;
    private readonly Dictionary<string, IReadOnlyCollection<string>> _permissions;

    private Agent(
        string id,
        string name,
        string version,
        string role,
        IEnumerable<string> capabilities,
        IReadOnlyDictionary<string, IReadOnlyCollection<string>> permissions)
    {
        Id = id;
        Name = name;
        Version = version;
        Role = role;
        _capabilities = capabilities.ToList();
        _permissions = permissions.ToDictionary(
            pair => pair.Key,
            pair => (IReadOnlyCollection<string>)pair.Value.ToArray(),
            StringComparer.OrdinalIgnoreCase);
        Status = AgentStatus.Inactive;
    }

    public string Id { get; }
    public string Name { get; private set; }
    public string Version { get; private set; }
    public string Role { get; private set; }
    public IReadOnlyCollection<string> Capabilities => _capabilities.AsReadOnly();
    public IReadOnlyDictionary<string, IReadOnlyCollection<string>> Permissions => _permissions;
    public AgentStatus Status { get; private set; }

    public static Agent Create(
        string id,
        string name,
        string version,
        string role,
        IEnumerable<string> capabilities,
        IReadOnlyDictionary<string, IReadOnlyCollection<string>> permissions)
    {
        ValidateRequired(id, nameof(id));
        ValidateRequired(name, nameof(name));
        ValidateRequired(version, nameof(version));
        ValidateRequired(role, nameof(role));

        ArgumentNullException.ThrowIfNull(capabilities);
        ArgumentNullException.ThrowIfNull(permissions);

        var capabilityList = capabilities
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (capabilityList.Length == 0)
        {
            throw new AgentValidationException("An agent must declare at least one capability.");
        }

        if (permissions.Count == 0)
        {
            throw new AgentValidationException("An agent must declare permissions.");
        }

        return new Agent(id.Trim(), name.Trim(), version.Trim(), role.Trim(), capabilityList, permissions);
    }

    public void UpdateMetadata(string name, string version, string role)
    {
        ValidateRequired(name, nameof(name));
        ValidateRequired(version, nameof(version));
        ValidateRequired(role, nameof(role));

        Name = name.Trim();
        Version = version.Trim();
        Role = role.Trim();
    }

    public void Activate() => Status = AgentStatus.Active;

    public void Deactivate() => Status = AgentStatus.Inactive;

    private static void ValidateRequired(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new AgentValidationException($"{parameterName} is required.");
        }
    }
}

public enum AgentStatus
{
    Inactive = 0,
    Active = 1
}

public sealed class AgentValidationException(string message) : Exception(message);
