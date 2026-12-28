using MediatR;

namespace BusinessSquare.BuildingBlocks.Application;

public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>;
