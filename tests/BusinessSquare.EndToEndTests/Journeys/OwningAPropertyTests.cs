using BusinessSquare.IntegrationTests;
using Xunit;
using Xunit.Abstractions;

namespace BusinessSquare.EndToEndTests.Journeys;

public class OwningAPropertyTests(TestedSystem system, ITestOutputHelper output) : Journey(system, output)
{
    [Fact]
    public async Task Partners_buy_a_property_sign_an_agreement_and_one_of_them_sells()
    {
        var company = await OpenCompanyAsync();
        var (management, finance) = (await HireAsync("Management", company), await HireAsync("Finance", company));
        var property = await AddPropertyAsync(Admin, company, $"P-{Run}", "ThirdPartyManagement");
        var (ownerships, agreements) = ($"properties/{property}/ownerships", $"properties/{property}/agreements");

        Step("Finance registers three owners; two of them hold 60% and 40%");
        var (nadia, omar, laila) = (await OwnerAsync("Nadia"), await OwnerAsync("Omar"), await OwnerAsync("Laila"));
        await finance.Api.CreateAsync(ownerships, new { ownerId = nadia, sharePercentage = 60, effectiveFrom = "2026-01-01" });
        var omarsShare = await finance.Api.CreateAsync(ownerships, new { ownerId = omar, sharePercentage = 40, effectiveFrom = "2026-01-01" });
        Refused("ownership.exceeds_100", await finance.Api.PostAsync(ownerships, new { ownerId = laila, sharePercentage = 1, effectiveFrom = "2026-06-01" }));

        Step("Only an owner can sign, and only the kind of agreement that fits the property");
        object Agreement(Guid ownerId, string type) => new { ownerId, type, referenceNumber = $"A-{Run}", startDate = "2026-01-01", endDate = "2027-12-31" };
        Refused("agreement.party_is_not_owner", await finance.Api.PostAsync(agreements, Agreement(laila, "ThirdPartyManagement")));
        Refused("agreement.type_does_not_match_property", await finance.Api.PostAsync(agreements, Agreement(nadia, "MasterLease")));
        var agreement = await finance.Api.CreateAsync(agreements, Agreement(nadia, "ThirdPartyManagement"));

        Step("Finance cannot approve what it drafted, and the super admin can only read it; Management approves");
        Is(403, await SetStatusAsync(finance.Api, "Active"));
        Is(403, await SetStatusAsync(Admin, "Active"));
        Is(403, await management.Api.PostAsync(agreements, Agreement(nadia, "ThirdPartyManagement")));
        Is(200, await SetStatusAsync(management.Api, "Active"));

        Step("Omar sells his share to Laila without a gap");
        var version = (await management.Api.GetAsync(ownerships)).Data.EnumerateArray().Single(x => x.GetProperty("id").GetGuid() == omarsShare).GetProperty("version").GetUInt32();
        Is(200, await finance.Api.PostAsync($"{ownerships}/{omarsShare}/end", new { lastDay = "2026-05-31", version }));
        await finance.Api.CreateAsync(ownerships, new { ownerId = laila, sharePercentage = 40, effectiveFrom = "2026-06-01" });
        Assert.Equal(3, (await finance.Api.GetAsync(ownerships)).Data.GetArrayLength());

        Step("The agreement is terminated, for good");
        Is(200, await SetStatusAsync(management.Api, "Terminated"));
        Refused("agreement.invalid_transition", await SetStatusAsync(management.Api, "Active"));

        Task<Guid> OwnerAsync(string name) => finance.Api.CreateAsync("owners", new { organizationId = company, details = new { type = "Individual", nameAr = name, nameEn = name } });

        async Task<ApiResult> SetStatusAsync(ApiClient api, string status)
        {
            var current = Assert.Single((await api.GetAsync(agreements)).Data.EnumerateArray()).GetProperty("version").GetUInt32();
            return await api.PutAsync($"{agreements}/{agreement}/status", new { status, version = current });
        }
    }
}
