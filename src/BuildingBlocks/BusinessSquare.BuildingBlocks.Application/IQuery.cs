using MediatR;

namespace BusinessSquare.BuildingBlocks.Application;

/// <summary>Reads state. Never commits.</summary>
public interface IQuery<out TResponse> : IRequest<TResponse>;
