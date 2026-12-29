using System.Net.Http.Headers;

namespace BusinessSquare.IntegrationTests.Samples;

/// <summary>One of every kind of record, all belonging to the same company.</summary>
public sealed record World(
    Guid Company, Guid Property, Guid Building, Guid Floor, Guid Unit, Guid Media, Guid Owner, Guid Ownership, Guid Agreement, Guid Tenant,
    Guid Member, Guid User, Guid Role, Guid PublishedUnit, Guid Lead, Guid Viewing, Guid Employee, string UserEmail)
{
    public static async Task<World> CreateAsync(ApiFactory api)
    {
        var company = await api.NewCompanyAsync();
        var (property, building, floor) = await api.NewFloorAsync(company);
        var unit = await api.NewUnitAsync(floor);
        var media = await api.Admin.CreateAsync($"units/{unit}/media", File("FloorPlan", "%PDF-1.7 plan"u8.ToArray(), "plan.pdf"));
        var owner = await api.NewOwnerAsync(company);
        var ownership = await api.Admin.CreateAsync($"properties/{property}/ownerships", new { ownerId = owner, sharePercentage = 40, effectiveFrom = "2026-01-01" });
        var agreement = await api.Admin.CreateAsync($"properties/{property}/agreements",
            new { ownerId = owner, type = "Lease", coverage = "Property", referenceNumber = api.Unique("REF"), startDate = "2026-01-01" });
        var tenant = await api.Admin.CreateAsync("tenants", new { servicingOrganizationId = company, nameAr = "مستأجر", nameEn = "Tenant" });
        var (_, member, memberEmail) = await api.NewUserAsync("TenantEmployee");
        await api.Admin.PostAsync($"tenants/{tenant}/members", new { email = memberEmail, role = "Employee" });
        var (_, user, userEmail) = await api.NewUserAsync("Finance", company);
        var role = await api.Admin.CreateAsync("roles", new { name = api.Unique("Role"), permissions = new[] { "Units.View" } });
        var published = await api.NewPublishedUnitAsync(floor);
        var lead = await api.NewLeadAsync(published);
        var viewing = await api.NewViewingAsync(await api.NewLeadAsync(published));
        // So that the requests are also the admin's own.
        await api.ExecuteAsync($"UPDATE leasing.\"Leads\" SET \"EmployeeId\" = '{await api.AdminIdAsync()}' WHERE \"OrganizationId\" = '{company}'");
        return new World(company, property, building, floor, unit, media, owner, ownership, agreement, tenant, member, user, role, published, lead, viewing, await api.AdminIdAsync(), userEmail);
    }

    /// <summary>The same shape, but none of the records exist.</summary>
    public static World Missing() => new(New(), New(), New(), New(), New(), New(), New(), New(), New(), New(), New(), New(), New(), New(), New(), New(), New(), "nobody@test.local");

    public static MultipartFormDataContent File(string kind, byte[] bytes, string name, string claimedType = "application/octet-stream")
    {
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(claimedType);
        return new MultipartFormDataContent { { new StringContent(kind), "kind" }, { file, "file", name } };
    }

    /// <summary>Turns "units/{id}/media/{mediaId}" into an address inside this world.</summary>
    public string Path(string template)
    {
        var main = template.Split('/')[0] switch
        {
            "organizations" => Company, "properties" => Property, "units" => Unit, "owners" => Owner, "tenants" => Tenant, "users" => User, "roles" => Role,
            "leads" or "my-leads" => Lead, "viewings" or "my-viewings" => Viewing, "public" => Unit,
            _ => Guid.Empty
        };
        return template.Replace("{id}", $"{main}").Replace("{propertyId}", $"{Property}").Replace("{buildingId}", $"{Building}")
            .Replace("{floorId}", $"{Floor}").Replace("{mediaId}", $"{Media}").Replace("{ownershipId}", $"{Ownership}")
            .Replace("{agreementId}", $"{Agreement}").Replace("{userId}", $"{Member}").Replace("{leadId}", $"{Lead}");
    }

    private static Guid New() => Guid.NewGuid();
}
