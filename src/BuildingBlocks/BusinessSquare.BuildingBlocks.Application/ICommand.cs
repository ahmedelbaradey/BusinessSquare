using MediatR;

namespace BusinessSquare.BuildingBlocks.Application;

/// <summary>Changes state. Validated, then run inside the owning module's transaction.</summary>
public interface ICommand<out TResponse> : IRequest<TResponse>;
