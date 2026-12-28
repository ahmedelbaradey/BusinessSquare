namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface IRoleWriter
{
    Task<Guid> CreateAsync(string name, IReadOnlyCollection<string> permissions, CancellationToken ct);
    Task SetPermissionsAsync(Guid id, IReadOnlyCollection<string> permissions, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
