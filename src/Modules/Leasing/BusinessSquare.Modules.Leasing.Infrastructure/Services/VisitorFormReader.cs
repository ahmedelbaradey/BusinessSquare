using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Features.VisitorForms;
using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>Turns what was typed into what is kept. An empty answer is no answer.</summary>
internal static class VisitorFormReader
{
    public static Visitor ToVisitor(this IVisitorForm form, string? email = null) =>
        PhoneNumber.TryNormalize(form.Phone, out var phone)
            ? new Visitor(form.Name.Trim(), phone, Given(email), Given(form.Company))
            : throw new BusinessRuleException(ValidationErrorCodes.PhoneNumber);

    public static LeadOrigin ToOrigin(this IVisitorForm form) =>
        new(form.Language, Given(form.Page), Given(form.UtmSource), Given(form.UtmMedium), Given(form.UtmCampaign));

    public static string? Given(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
