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
        if (!response.Succeeded) throw new FailedResponseException(response.StatusCode, response.Code!);
        return StatusCode(response.StatusCode, response);
    }
}
