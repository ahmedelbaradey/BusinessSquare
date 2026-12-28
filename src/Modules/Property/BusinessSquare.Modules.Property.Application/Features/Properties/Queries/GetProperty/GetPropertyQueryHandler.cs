using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.GetProperty;

internal sealed class GetPropertyQueryHandler(IPropertyReader properties, IOrganizationDirectory organizations) : IQueryHandler<GetPropertyQuery, BaseResponse<PropertyDto>>
{
    public async Task<BaseResponse<PropertyDto>> Handle(GetPropertyQuery request, CancellationToken ct)
    {
        var property = await properties.GetAsync(request.Id, ct);
        var names = await organizations.GetNamesAsync([property.OperatorOrganizationId], ct);
        return Response.Success(property with { OperatorName = names.GetValueOrDefault(property.OperatorOrganizationId) });
    }
}
