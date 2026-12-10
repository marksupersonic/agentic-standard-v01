using MakBot.AgentRegistry.Application;
using MakBot.AgentRegistry.Domain;
using MakBot.AgentRegistry.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("AgentRegistry")
    ?? throw new InvalidOperationException("ConnectionStrings:AgentRegistry is required.");

builder.Services.AddDbContext<AgentRegistryDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IAgentRepository, PostgreSqlAgentRepository>();
builder.Services.AddSingleton<IAgentAuditSink, LoggingAgentAuditSink>();
builder.Services.AddScoped<AgentRegistryService>();

var app = builder.Build();

app.MapGet("/agents", async (AgentRegistryService service, CancellationToken cancellationToken) =>
    Results.Ok(await service.ListAsync(cancellationToken)));

app.MapGet("/agents/{id}", async (string id, AgentRegistryService service, CancellationToken cancellationToken) =>
{
    var agent = await service.GetAsync(id, cancellationToken);
    return agent is null ? Results.NotFound() : Results.Ok(agent);
});

app.MapPost("/agents", async (CreateAgentRequest request, AgentRegistryService service, CancellationToken cancellationToken) =>
{
    try
    {
        var agent = await service.CreateAsync(
            request.Id,
            request.Name,
            request.Version,
            request.Role,
            request.Capabilities,
            request.Permissions,
            cancellationToken);
        return Results.Created($"/agents/{agent.Id}", agent);
    }
    catch (AgentAlreadyExistsException exception)
    {
        return Results.Conflict(new { error = exception.Message });
    }
    catch (AgentValidationException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});

app.MapPatch("/agents/{id}", async (
    string id,
    UpdateAgentRequest request,
    AgentRegistryService service,
    CancellationToken cancellationToken) =>
{
    try
    {
        await service.UpdateMetadataAsync(id, request.Name, request.Version, request.Role, cancellationToken);
        return Results.NoContent();
    }
    catch (AgentNotFoundException exception)
    {
        return Results.NotFound(new { error = exception.Message });
    }
    catch (AgentValidationException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});

app.MapPost("/agents/{id}/activate", async (string id, AgentRegistryService service, CancellationToken cancellationToken) =>
    await ChangeStatus(id, service.ActivateAsync, cancellationToken));

app.MapPost("/agents/{id}/deactivate", async (string id, AgentRegistryService service, CancellationToken cancellationToken) =>
    await ChangeStatus(id, service.DeactivateAsync, cancellationToken));

app.Run();

static async Task<IResult> ChangeStatus(
    string id,
    Func<string, CancellationToken, Task> operation,
    CancellationToken cancellationToken)
{
    try
    {
        await operation(id, cancellationToken);
        return Results.NoContent();
    }
    catch (AgentNotFoundException exception)
    {
        return Results.NotFound(new { error = exception.Message });
    }
}

public sealed record CreateAgentRequest(
    string Id,
    string Name,
    string Version,
    string Role,
    IReadOnlyCollection<string> Capabilities,
    IReadOnlyDictionary<string, IReadOnlyCollection<string>> Permissions);

public sealed record UpdateAgentRequest(string Name, string Version, string Role);
