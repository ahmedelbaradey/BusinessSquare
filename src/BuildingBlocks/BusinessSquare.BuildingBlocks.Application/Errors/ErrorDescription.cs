using System.Net;

namespace BusinessSquare.BuildingBlocks.Application.Errors;

/// <summary>What to tell the client about a failure.</summary>
/// <param name="NeedsAttention">True when the failure points at a problem with the system, not the request, and must be logged.</param>
public sealed record ErrorDescription(HttpStatusCode Status, string Code, bool NeedsAttention = false)
{
    public object[] Args { get; init; } = [];
    public IReadOnlyList<FieldError> Fields { get; init; } = [];
}
