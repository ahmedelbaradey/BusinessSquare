using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;

/// <summary>What a visitor fills in on the website. Only the name and the phone number are required (R04).</summary>
/// <param name="SubmissionId">Made by the form when it opens, so that a repeated click or a lost answer makes no second request.</param>
public sealed record RequestViewingCommand(
    Guid SubmissionId, Guid UnitId, string Name, string Phone, string? Email, string? Company, ContactMethod ContactBy, int? TeamSize, DateOnly? MoveInDate,
    string? Notes, string Language, string? Page, string? UtmSource, string? UtmMedium, string? UtmCampaign) : ICommand<BaseResponse<string>>;
