using System.Text.Json;
using System.Text.Json.Nodes;

namespace BusinessSquare.IntegrationTests.Samples;

/// <summary>A valid JSON body for every endpoint that takes one, for tests to send as it is or to spoil one field at a time.</summary>
public static class RequestSamples
{
    public static readonly string[] Operations = [.. Bodies(World.Missing(), "X", 1).Keys];

    public static JsonObject Body(string operation, World world, string code, uint version = 0) =>
        JsonSerializer.SerializeToNode(Bodies(world, code, version)[operation])!.AsObject();

    /// <summary>Every place in a body that holds a value, as "details.nameAr".</summary>
    public static IEnumerable<string> Fields(JsonObject body, string prefix = "") => body.SelectMany(x =>
        x.Value is JsonObject child ? Fields(child, $"{prefix}{x.Key}.").Append(prefix + x.Key) : [prefix + x.Key]);

    public static JsonObject With(this JsonObject body, string field, JsonNode? value)
    {
        var parts = field.Split('.');
        var parent = parts[..^1].Aggregate(body, (node, name) => node[name]!.AsObject());
        parent[parts[^1]] = value;
        return body;
    }

    private static Dictionary<string, object> Bodies(World w, string code, uint version)
    {
        var property = new
        {
            nameAr = "برج", nameEn = "Tower", descriptionAr = "وصف", descriptionEn = "Text", governorate = "Cairo", city = "New Cairo",
            addressAr = "شارع التسعين", addressEn = "90th Street", latitude = 30.01, longitude = 31.4
        };
        var unit = new { type = "PrivateOffice", areaSqm = 50, capacity = 5, nameAr = "مكتب", nameEn = "Office", descriptionAr = "وصف", descriptionEn = "Text", deliveryLevels = new[] { "FullyFinished", "Serviced" } };
        var owner = new { type = "Company", nameAr = "مالك", nameEn = "Owner", identificationNumber = "123", email = "owner@test.local", phone = "0100" };
        return new Dictionary<string, object>
        {
            ["POST auth/sign-in"] = new { email = "nobody@test.local", password = "wrong" },
            ["POST auth/refresh"] = new { refreshToken = "unknown" },
            ["POST auth/change-password"] = new { currentPassword = "wrong", newPassword = "Another-Passw0rd!" },
            ["POST users"] = new
            {
                fullName = "Sara", email = $"{code}@test.local", phoneNumber = "0100", preferredLanguage = "ar", password = ApiFactory.Password,
                roles = Array.Empty<string>(), organizationRoles = RoleChoice.In("Finance", w.Company)
            },
            ["PUT users/{id}"] = new { fullName = "Sara", phoneNumber = "0100", preferredLanguage = "ar" },
            ["PUT users/{id}/roles"] = RoleChoice.Only("Finance", w.Company),
            ["PUT users/{id}/status"] = new { status = "Active", reason = "Back from leave" },
            ["POST roles"] = new { name = code, permissions = new[] { "Units.View" } },
            ["PUT roles/{id}/permissions"] = new { permissions = new[] { "Units.View" } },
            ["POST organizations"] = new { code, nameAr = "فرع", nameEn = "Branch", parentOrganizationId = w.Company, commercialRegistrationNumber = "1", taxNumber = "2" },
            ["PUT organizations/{id}"] = new { nameAr = "شركة", nameEn = "Company", commercialRegistrationNumber = "1", taxNumber = "2", isActive = true, version },
            ["POST tenants"] = new
            {
                servicingOrganizationId = w.Company, nameAr = "مستأجر", nameEn = "Tenant", commercialRegistrationNumber = "1", taxNumber = "2",
                contactEmail = "tenant@test.local", contactPhone = "0100"
            },
            ["PUT tenants/{id}"] = new
            {
                nameAr = "مستأجر", nameEn = "Tenant", commercialRegistrationNumber = "1", taxNumber = "2", contactEmail = "tenant@test.local",
                contactPhone = "0100", status = "Active", version
            },
            ["POST tenants/{id}/members"] = new { email = w.UserEmail, role = "Employee" },
            ["POST properties"] = new { operatorOrganizationId = w.Company, code, details = property },
            ["PUT properties/{id}"] = new { details = property, isActive = true, version },
            ["POST properties/{id}/buildings"] = new { code, nameAr = "مبنى", nameEn = "Building" },
            ["PUT properties/{id}/buildings/{buildingId}"] = new { nameAr = "مبنى", nameEn = "Building", version },
            ["POST properties/{id}/buildings/{buildingId}/floors"] = new { number = 7, grossAreaSqm = 900.5 },
            ["PUT properties/{id}/floors/{floorId}"] = new { grossAreaSqm = 900.5, version },
            ["POST units"] = new { floorId = w.Floor, code, details = unit },
            ["PUT units/{id}"] = new { floorId = w.Floor, details = unit, version },
            ["PUT units/{id}/physical-status"] = new { status = "Ready", version },
            ["PUT units/{id}/availability"] = new { status = "Open", version },
            ["POST units/{id}/block"] = new { reason = "Works", until = "2099-12-31", version },
            ["PUT units/{id}/commercial-status"] = new { status = "Reserved", version },
            ["POST units/{id}/publish"] = new { version },
            ["POST units/{id}/unpublish"] = new { version },
            ["POST public/viewing-requests"] = new
            {
                submissionId = Guid.NewGuid(), unitId = w.PublishedUnit, name = "Sara", phone = "01012345678", email = "visitor@test.local", company = "Studio",
                contactBy = "PhoneCall", teamSize = 5, moveInDate = "2027-02-01", notes = "Near the metro", language = "ar", page = "/ar/units/1",
                utmSource = "meta", utmMedium = "cpc", utmCampaign = "autumn"
            },
            ["POST public/space-requests"] = new
            {
                submissionId = Guid.NewGuid(), areaSqm = 1200.5, city = "New Cairo", teamSize = 150, deliveryLevel = "CoreAndShell", moveInDate = "2027-02-01",
                name = "Sara", phone = "01012345678", company = "Studio", language = "ar", page = "/ar/space-request", utmSource = "meta", utmMedium = "cpc", utmCampaign = "autumn"
            },
            ["PUT leads/{id}/employee"] = new { employeeId = w.User, version },
            ["PUT leads/{id}/contact"] = new { contactId = "contact-1" },
            ["POST leads/{leadId}/viewings"] = new { startsAt = "2099-01-05T10:00:00+02:00", employeeId = w.Employee },
            ["POST my-leads/{leadId}/viewings"] = new { startsAt = "2099-01-05T10:00:00+02:00" },
            ["PUT viewings/{id}/appointment"] = new { startsAt = "2099-01-05T10:00:00+02:00", employeeId = w.Employee, version },
            ["PUT my-viewings/{id}/appointment"] = new { startsAt = "2099-01-05T10:00:00+02:00", version },
            ["PUT viewings/{id}/cancellation"] = new { version },
            ["PUT my-viewings/{id}/cancellation"] = new { version },
            ["PUT viewings/{id}/outcome"] = new { outcome = "Interested", version },
            ["PUT my-viewings/{id}/outcome"] = new { outcome = "Interested", version },
            ["POST owners"] = new { organizationId = w.Company, details = owner },
            ["PUT owners/{id}"] = new { details = owner, version },
            ["POST properties/{propertyId}/ownerships"] = new { ownerId = w.Owner, sharePercentage = 10, effectiveFrom = "2025-01-01", effectiveTo = "2025-06-30" },
            ["POST properties/{propertyId}/ownerships/{ownershipId}/end"] = new { lastDay = "2026-12-31", version },
            ["POST properties/{propertyId}/agreements"] = new { ownerId = w.Owner, type = "Lease", coverage = "Floor", placeId = w.Floor, referenceNumber = code, startDate = "2026-01-01", endDate = "2026-12-31" },
            ["PUT properties/{propertyId}/agreements/{agreementId}/status"] = new { status = "Active", version }
        };
    }
}
