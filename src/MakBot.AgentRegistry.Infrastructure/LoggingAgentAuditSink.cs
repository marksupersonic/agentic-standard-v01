using MakBot.AgentRegistry.Application;
using Microsoft.Extensions.Logging;

namespace MakBot.AgentRegistry.Infrastructure;

public sealed class LoggingAgentAuditSink(ILogger<LoggingAgentAuditSink> logger) : IAgentAuditSink
{
    public Task RecordAsync(AgentAuditEvent auditEvent, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Agent registry operation {Operation} completed for agent {AgentId} with status {Status} at {TimestampUtc}",
            auditEvent.Operation,
            auditEvent.AgentId,
            auditEvent.Status,
            auditEvent.TimestampUtc);

        return Task.CompletedTask;
    }
}
