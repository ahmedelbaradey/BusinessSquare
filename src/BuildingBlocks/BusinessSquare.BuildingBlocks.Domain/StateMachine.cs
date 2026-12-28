namespace BusinessSquare.BuildingBlocks.Domain;

/// <summary>An explicit table of the transitions a status may make.</summary>
public sealed class StateMachine<TState>(string errorCode, IReadOnlyDictionary<TState, TState[]> transitions)
    where TState : struct, Enum
{
    public IReadOnlyList<TState> NextStates(TState from) => transitions.TryGetValue(from, out var next) ? next : [];

    public void EnsureCanMove(TState from, TState to)
    {
        if (!NextStates(from).Contains(to))
            throw new BusinessRuleException(errorCode, from, to);
    }
}
