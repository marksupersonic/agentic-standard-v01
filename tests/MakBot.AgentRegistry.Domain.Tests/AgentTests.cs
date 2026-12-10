using MakBot.AgentRegistry.Domain;

namespace MakBot.AgentRegistry.Domain.Tests;

public sealed class AgentTests
{
    private static readonly IReadOnlyDictionary<string, IReadOnlyCollection<string>> Permissions =
        new Dictionary<string, IReadOnlyCollection<string>>
        {
            ["read"] = ["specs/**"],
            ["write"] = ["src/**"]
        };

    [Fact]
    public void Create_starts_inactive()
    {
        var agent = Agent.Create("developer-agent", "Developer", "0.1.0", "implementation", ["code"], Permissions);

        Assert.Equal(AgentStatus.Inactive, agent.Status);
    }

    [Fact]
    public void Create_rejects_empty_capabilities()
    {
        var exception = Assert.Throws<AgentValidationException>(() =>
            Agent.Create("developer-agent", "Developer", "0.1.0", "implementation", [], Permissions));

        Assert.Contains("capability", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Activate_and_deactivate_change_status()
    {
        var agent = Agent.Create("developer-agent", "Developer", "0.1.0", "implementation", ["code"], Permissions);

        agent.Activate();
        Assert.Equal(AgentStatus.Active, agent.Status);

        agent.Deactivate();
        Assert.Equal(AgentStatus.Inactive, agent.Status);
    }
}
