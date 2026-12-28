using System.Net;
using BusinessSquare.BuildingBlocks.Application;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Web;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected async Task<ActionResult<BaseResponse<T>>> Send<T>(IRequest<BaseResponse<T>> request)
    {
        var mediator = HttpContext.RequestServices.GetRequiredService<ISender>();
        var response = await mediator.Send(request, HttpContext.RequestAborted);
        // As an object, so that "data" is null instead of false or an empty id.
        if (!response.Succeeded) return StatusCode(response.StatusCode, Application.Response.Failure<object>((HttpStatusCode)response.StatusCode, response.Code!, response.Message, response.Errors));
        return StatusCode(response.StatusCode, response);
    }
}
