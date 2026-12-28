using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.CreateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.UpdateProperty;

namespace BusinessSquare.Modules.Properties.Application.Abstractions;

public interface IPropertyWriter
{
    Task<Guid> CreateAsync(CreatePropertyCommand command, CancellationToken ct);
    Task UpdateAsync(UpdatePropertyCommand command, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
