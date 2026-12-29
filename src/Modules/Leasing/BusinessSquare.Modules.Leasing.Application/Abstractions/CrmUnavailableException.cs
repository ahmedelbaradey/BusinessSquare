using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>The CRM could not be asked, so trying again later makes sense.</summary>
public sealed class CrmUnavailableException(DeliveryProblem problem, Exception? cause = null) : Exception($"The CRM could not be reached: {problem}", cause)
{
    public DeliveryProblem Problem { get; } = problem;
}
