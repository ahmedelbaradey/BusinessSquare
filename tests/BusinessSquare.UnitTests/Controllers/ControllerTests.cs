using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

/// <summary>
/// Checks one controller: what each action sends, and who may call it. Tests are named after the actions,
/// and <see cref="CompletenessTests"/> fails when an action has none.
/// </summary>
public abstract class ControllerTests<TController> where TController : ApiControllerBase
{
    protected const string Anyone = "anyone", SignedIn = "any signed-in user";
    protected static readonly Guid Id = Guid.NewGuid(), ChildId = Guid.NewGuid(), OtherId = Guid.NewGuid();
    protected const uint Version = 7;

    protected static async Task Sends(object expected, string access, Expression<Func<TController, Task>> call, [CallerMemberName] string test = "")
    {
        var action = ((MethodCallExpression)call.Body).Method;
        Assert.Equal(test, action.Name);

        var sender = new RecordingSender();
        await using var services = new ServiceCollection().AddSingleton<ISender>(sender).BuildServiceProvider();
        var controller = ActivatorUtilities.CreateInstance<TController>(services);
        controller.ControllerContext = new ControllerContext { HttpContext = RequestFrom(services) };
        await call.Compile()(controller);

        Assert.Equal(expected, Assert.Single(sender.Sent));
        Assert.Equal(access, AccessTo(action));
    }

    private static HttpContext RequestFrom(IServiceProvider services)
    {
        var context = new DefaultHttpContext { RequestServices = services };
        context.Connection.RemoteIpAddress = IPAddress.Loopback;
        context.Request.Headers.UserAgent = "unit-test";
        return context;
    }

    // An action without a policy still needs a signed-in user: the host's fallback policy, covered by the integration tests.
    private static string AccessTo(MethodInfo action) =>
        (action.GetCustomAttribute<AllowAnonymousAttribute>() ?? typeof(TController).GetCustomAttribute<AllowAnonymousAttribute>()) is not null
            ? Anyone
            : action.GetCustomAttributes<AuthorizeAttribute>().Concat(typeof(TController).GetCustomAttributes<AuthorizeAttribute>())
                .Select(x => x.Policy!).ToList() is { Count: > 0 } policies ? string.Join(" + ", policies) : SignedIn;
}
