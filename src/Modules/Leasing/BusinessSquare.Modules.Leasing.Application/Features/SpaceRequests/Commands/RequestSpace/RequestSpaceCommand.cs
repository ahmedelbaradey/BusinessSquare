using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Leasing.Application.Features.VisitorForms;

namespace BusinessSquare.Modules.Leasing.Application.Features.SpaceRequests.Commands.RequestSpace;

/// <summary>What someone looks for when no unit on the website suits them (R53, R55). Only the name and the phone number are required.</summary>
/// <param name="City">Null for any location.</param>
/// <param name="TeamSize">Number of employees.</param>
public sealed record RequestSpaceCommand(
    Guid SubmissionId, decimal? AreaSqm, string? City, int? TeamSize, DeliveryLevel? DeliveryLevel, DateOnly? MoveInDate, string Name, string Phone, string? Company,
    string Language, string? Page, string? UtmSource, string? UtmMedium, string? UtmCampaign) : IVisitorForm, ICommand<BaseResponse<string>>;
