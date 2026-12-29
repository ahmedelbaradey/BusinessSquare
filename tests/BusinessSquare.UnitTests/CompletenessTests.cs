using System.Reflection;
using BusinessSquare.Api.Controllers;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using Xunit;

namespace BusinessSquare.UnitTests;

/// <summary>New endpoints, handlers and validators cannot arrive without a unit test.</summary>
public class CompletenessTests
{
    private static readonly Assembly[] Production =
    [
        typeof(DashboardController).Assembly, typeof(PagedQueryValidator).Assembly,
        .. new[] { "Identity", "Organizations", "Tenancy", "Property", "Inventory", "Ownership", "Leasing" }
            .SelectMany(x => new[] { "Api", "Application" }.Select(layer => Assembly.Load($"BusinessSquare.Modules.{x}.{layer}")))
    ];

    [Fact]
    public void Every_controller_action_has_a_test_named_after_it()
    {
        var actions = Classes().Where(x => x.IsAssignableTo(typeof(ApiControllerBase)))
            .SelectMany(x => x.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly).Select(a => $"{x.Name}Tests.{a.Name}")).ToList();
        Assert.True(actions.Count > 60);
        Assert.Empty(actions.Except(Tests().Select(x => $"{x.DeclaringType!.Name}.{x.Name}")));
    }

    [Theory]
    [InlineData("Handler", "Handlers", 60)]
    [InlineData("Validator", "Validators", 35)]
    public void Every_handler_and_validator_has_a_test_that_starts_with_its_name(string suffix, string folder, int atLeast)
    {
        var names = Classes().Where(x => x.Name.EndsWith(suffix) && !x.IsGenericTypeDefinition).Select(x => x.Name).ToList();
        Assert.True(names.Count >= atLeast, $"only {names.Count} found");
        var tests = Tests().Where(x => x.DeclaringType!.Namespace == $"BusinessSquare.UnitTests.{folder}").Select(x => x.Name.Split('_')[0]).ToHashSet();
        Assert.Empty(names.Except(tests));
    }

    private static IEnumerable<Type> Classes() => Production.SelectMany(x => x.GetTypes()).Where(x => x is { IsClass: true, IsAbstract: false, IsNested: false });

    private static IEnumerable<MethodInfo> Tests() =>
        typeof(CompletenessTests).Assembly.GetTypes().SelectMany(x => x.GetMethods()).Where(x => x.GetCustomAttribute<FactAttribute>() is not null);
}
