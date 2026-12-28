using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using MediatR;

namespace BusinessSquare.UnitTests.Controllers;

/// <summary>Stands in for MediatR: remembers what a controller sent and answers with an empty success.</summary>
internal sealed class RecordingSender : ISender
{
    public List<object> Sent { get; } = [];

    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        Sent.Add(request);
        return Task.FromResult((TResponse)AnswerOf(typeof(TResponse)));
    }

    public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest => throw new NotSupportedException();
    public Task<object?> Send(object request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public IAsyncEnumerable<T> CreateStream<T>(IStreamRequest<T> request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

    private static object AnswerOf(Type type) => type == typeof(BaseResponse<MediaContent>)
        ? Response.Success(new MediaContent(Stream.Null, "application/pdf", "plan.pdf"))
        : typeof(Response).GetMethod(nameof(Response.Success))!.MakeGenericMethod(type.GetGenericArguments()).Invoke(null, [null])!;
}
