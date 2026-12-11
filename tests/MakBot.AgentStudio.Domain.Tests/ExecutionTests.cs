using MakBot.AgentStudio.Domain;
using Xunit;

namespace MakBot.AgentStudio.Domain.Tests;

public sealed class ExecutionTests
{
    [Fact]
    public void RequestApproval_is_rejected_before_start()
    {
        var execution = new Execution();

        Assert.Throws<ExecutionDomainException>(execution.RequestApproval);
        Assert.Equal(ExecutionState.Requested, execution.State);
    }

    [Fact]
    public void Approval_requires_an_actor_and_resumes_a_paused_execution()
    {
        var execution = new Execution();
        Assert.Equal(ExecutionState.Requested, execution.State);
        execution.Start();
        execution.RequestApproval();

        Assert.Throws<ExecutionDomainException>(() => execution.DecideApproval(" ", approved: true));
        Assert.Throws<ExecutionDomainException>(execution.Start);
        Assert.Throws<ExecutionDomainException>(execution.Succeed);
        Assert.Equal(ExecutionState.AwaitingApproval, execution.State);

        execution.DecideApproval("reviewer", approved: true);
        Assert.Equal(ExecutionState.Running, execution.State);
        execution.Succeed();
        Assert.Equal(ExecutionState.Succeeded, execution.State);
        Assert.Throws<ExecutionDomainException>(execution.Cancel);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Execution_fails_after_runtime_failure_or_human_rejection(bool rejected)
    {
        var execution = new Execution();
        execution.Start();
        if (rejected)
        {
            execution.RequestApproval();
            execution.DecideApproval("reviewer", approved: false);
        }
        else
        {
            execution.Fail();
        }

        Assert.Equal(ExecutionState.Failed, execution.State);
        Assert.Throws<ExecutionDomainException>(execution.Start);
    }

    [Theory]
    [InlineData(ExecutionState.Requested)]
    [InlineData(ExecutionState.Running)]
    [InlineData(ExecutionState.AwaitingApproval)]
    public void Cancellation_is_terminal(ExecutionState from)
    {
        var execution = new Execution();
        if (from != ExecutionState.Requested)
        {
            execution.Start();
        }

        if (from == ExecutionState.AwaitingApproval)
        {
            execution.RequestApproval();
        }

        execution.Cancel();
        Assert.Equal(ExecutionState.Cancelled, execution.State);
        Assert.Throws<ExecutionDomainException>(() => execution.DecideApproval("reviewer", approved: true));
        Assert.Throws<ExecutionDomainException>(execution.Cancel);
    }
}
