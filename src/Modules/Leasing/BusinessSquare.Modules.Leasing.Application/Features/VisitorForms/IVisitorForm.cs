namespace BusinessSquare.Modules.Leasing.Application.Features.VisitorForms;

/// <summary>What every form on the website sends.</summary>
public interface IVisitorForm
{
    /// <summary>Made by the form when it opens, so that a repeated click or a lost answer makes no second request.</summary>
    Guid SubmissionId { get; }
    string Name { get; }
    string Phone { get; }
    string? Company { get; }
    int? TeamSize { get; }

    /// <summary>"ar" or "en".</summary>
    string Language { get; }
    string? Page { get; }
    string? UtmSource { get; }
    string? UtmMedium { get; }
    string? UtmCampaign { get; }
}
