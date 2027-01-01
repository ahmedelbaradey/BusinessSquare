namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: lead. Each code is also the key of its message in SharedResources.</summary>
public static class LeadErrorCodes
{
    public const string NotFound = "lead.not_found";
    public const string EmployeeCannotTakeIt = "lead.employee_cannot_take_it";
    public const string NoContactToChoose = "lead.no_contact_to_choose";
    public const string NotOneOfTheContacts = "lead.not_one_of_the_contacts";
    public const string NothingToSend = "lead.nothing_to_send";
    public const string NoCompanyToTakeIt = "lead.no_company_to_take_it";
    public const string CrmUnavailable = "lead.crm_unavailable";
}
