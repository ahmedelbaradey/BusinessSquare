using System.Net;
using MediatR;

namespace BusinessSquare.BuildingBlocks.Application.Errors;

/// <summary>
/// The try/catch around every command and query. Whatever goes wrong in validation, in the handler or while saving becomes a
/// failed response with a code and a message in the caller's language. It wraps the unit of work, so by the time an error is
/// caught here, everything the handler did has been undone.
/// </summary>
public sealed class ErrorHandlingBehavior<TRequest, TResponse>(ErrorDescriber errors) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : IResponse<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        try
        {
            var response = await next();
            // A failure the handler returned instead of throwing, so that its work is kept. It only lacks its message.
            return response.Succeeded ? response : TResponse.From(errors.Fail((HttpStatusCode)response.StatusCode, response.Code!));
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            return TResponse.From(errors.Describe(exception, typeof(TRequest).Name));
        }
    }
}
