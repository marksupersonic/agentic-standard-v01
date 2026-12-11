namespace MakBot.AgentStudio.Domain;

public enum ExecutionState
{
    Requested,
    Running,
    AwaitingApproval,
    Succeeded,
    Failed,
    Cancelled
}

public sealed class Execution
{
    public ExecutionState State { get; private set; } = ExecutionState.Requested;

    public void Start() => Transition(ExecutionState.Running, ExecutionState.Requested);

    public void RequestApproval() => Transition(ExecutionState.AwaitingApproval, ExecutionState.Running);

    // The application must supply the human identity from the authenticated host.
    public void DecideApproval(string humanActorId, bool approved)
    {
        if (string.IsNullOrWhiteSpace(humanActorId))
        {
            throw new ExecutionDomainException("A human approver identity is required.");
        }

        Transition(approved ? ExecutionState.Running : ExecutionState.Failed, ExecutionState.AwaitingApproval);
    }

    public void Succeed() => Transition(ExecutionState.Succeeded, ExecutionState.Running);

    public void Fail() => Transition(ExecutionState.Failed, ExecutionState.Running);

    public void Cancel() => Transition(
        ExecutionState.Cancelled, ExecutionState.Requested, ExecutionState.Running, ExecutionState.AwaitingApproval);

    private void Transition(ExecutionState next, params ExecutionState[] allowedStates)
    {
        if (!allowedStates.Contains(State))
        {
            throw new ExecutionDomainException($"Cannot transition from {State} to {next}.");
        }

        State = next;
    }
}

public sealed class ExecutionDomainException(string message) : InvalidOperationException(message);
