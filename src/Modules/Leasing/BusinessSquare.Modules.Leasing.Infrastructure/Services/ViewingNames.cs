using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

internal sealed class ViewingNames(IPropertyDirectory properties, IUserDirectory users) : IViewingNames
{
    public async Task<IReadOnlyList<ViewingDto>> AddToAsync(IReadOnlyList<ViewingDto> viewings, CancellationToken ct)
    {
        if (viewings.Count == 0) return viewings;
        var places = await properties.GetNamesAsync([.. viewings.Select(x => x.PropertyId).Distinct()], ct);
        var employees = await users.GetProfilesAsync([.. viewings.Select(x => x.EmployeeId).Distinct()], ct);
        return [.. viewings.Select(x => x with { Property = places.GetValueOrDefault(x.PropertyId), EmployeeName = employees.GetValueOrDefault(x.EmployeeId)?.FullName })];
    }
}
