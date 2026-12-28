using System.Reflection;
using System.Resources;
using System.Globalization;
using System.Text.RegularExpressions;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Shared.Resources;
using FluentValidation;
using MediatR;
using Xunit;

namespace BusinessSquare.UnitTests;

/// <summary>The architecture rules that code review would otherwise have to catch.</summary>
public partial class ArchitectureTests
{
    private const string Prefix = "BusinessSquare.Modules.";
    private static readonly string[] Modules = ["Identity", "Organizations", "Tenancy", "Property", "Inventory", "Ownership"];

    private static IEnumerable<(string Module, string Layer, string[] References)> Assemblies() =>
        from module in Modules
        from layer in new[] { "Domain", "Application", "Infrastructure", "Api" }
        select (module, layer, Assembly.Load($"{Prefix}{module}.{layer}").GetReferencedAssemblies().Select(x => x.Name!).ToArray());

    [Fact]
    public void Modules_never_reference_each_other()
    {
        foreach (var (module, layer, references) in Assemblies())
            Assert.DoesNotContain(references, x => x.StartsWith(Prefix) && !x.StartsWith($"{Prefix}{module}."));
    }

    [Fact]
    public void Dependencies_point_inwards()
    {
        foreach (var (module, layer, references) in Assemblies())
        {
            string[] forbidden = layer switch
            {
                "Domain" => ["Application", "Infrastructure", "Api"],
                "Application" => ["Infrastructure", "Api"],
                "Infrastructure" => ["Api"],
                _ => []
            };
            Assert.DoesNotContain(references, x => forbidden.Any(f => x == $"{Prefix}{module}.{f}" || x == $"BusinessSquare.BuildingBlocks.{f}"));
        }
    }

    [Fact]
    public void Domain_and_application_know_nothing_about_persistence_or_the_web()
    {
        foreach (var (module, layer, references) in Assemblies().Where(x => x.Layer is "Domain" or "Application"))
            Assert.DoesNotContain(references, x => x.Contains("EntityFrameworkCore") || x.StartsWith("Npgsql")
                || (x.StartsWith("Microsoft.AspNetCore") && module != "Identity"));
    }

    [Fact]
    public void Every_error_code_has_an_english_and_an_arabic_message()
    {
        var codes = SourceFiles()
            .SelectMany(x => ErrorCode().Matches(File.ReadAllText(x)).Select(m => m.Groups[1].Value)).Distinct().ToList();
        Assert.True(codes.Count > 40, $"only {codes.Count} codes found; is the pattern still right?");

        var resources = new ResourceManager(typeof(SharedResources));
        foreach (var culture in new[] { CultureInfo.InvariantCulture, new CultureInfo("ar") })
        {
            var known = resources.GetResourceSet(culture, createIfNotExists: true, tryParents: false)!;
            Assert.All(codes, x => Assert.False(string.IsNullOrWhiteSpace(known.GetString(x)), $"{x} has no message in '{culture.Name}'"));
        }
    }

    private static IEnumerable<Type> Requests() =>
        from assembly in Assemblies().Where(x => x.Layer == "Application").Select(x => Assembly.Load($"{Prefix}{x.Module}.Application")).Append(typeof(Program).Assembly)
        from type in assembly.GetTypes()
        where type.IsClass && type.GetInterfaces().Any(i => i.IsGenericType && RequestKinds.Contains(i.GetGenericTypeDefinition()))
        select type;

    private static readonly Type[] RequestKinds = [typeof(ICommand<>), typeof(IQuery<>)];

    private static bool Handles(Type type, Type request) => type.GetInterfaces().Any(i =>
        i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>) && i.GenericTypeArguments[0] == request);

    private static bool Validates(Type type, Type request) => type.IsSubclassOf(typeof(AbstractValidator<>).MakeGenericType(request));

    /// <summary>"CreateUnitCommand" lives in "...Commands.CreateUnit", with "CreateUnitCommandHandler" and "CreateUnitCommandValidator".</summary>
    [Fact]
    public void Every_command_and_query_has_its_own_folder_with_its_handler_and_validator()
    {
        var requests = Requests().ToList();
        Assert.True(requests.Count > 40, $"only {requests.Count} requests found");
        foreach (var request in requests)
        {
            var kind = request.GetInterfaces().Any(x => x.IsGenericType && x.GetGenericTypeDefinition() == typeof(ICommand<>)) ? "Command" : "Query";
            var folder = $".{(kind == "Query" ? "Queries" : "Commands")}.{request.Name[..^kind.Length]}";
            Assert.EndsWith(kind, request.Name);
            Assert.EndsWith(folder, request.Namespace);

            var types = request.Assembly.GetTypes();
            var handler = Assert.Single(types, x => Handles(x, request));
            Assert.Equal((request.Namespace, request.Name + "Handler"), (handler.Namespace, handler.Name));
            foreach (var validator in types.Where(x => Validates(x, request)))
                Assert.Equal((request.Namespace, request.Name + "Validator"), (validator.Namespace, validator.Name));

            string[] allowed = [request.Name, request.Name + "Handler", request.Name + "Validator"];
            Assert.All(types.Where(x => x.Namespace == request.Namespace && !x.IsNested), x => Assert.Contains(x.Name, allowed));
        }
    }

    [Fact]
    public void A_handler_serves_exactly_one_request()
    {
        foreach (var handler in Requests().Select(x => x.Assembly).Distinct().SelectMany(x => x.GetTypes()))
            Assert.True(handler.GetInterfaces().Count(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)) <= 1, handler.FullName);
    }

    [Fact]
    public void Every_file_declares_one_type_named_after_the_file_in_the_namespace_of_its_folder()
    {
        var problems = new List<string>();
        foreach (var file in SourceFiles())
        {
            var text = File.ReadAllText(file);
            var types = TopLevelType().Matches(text).Select(x => x.Groups[1].Value).ToList();
            var name = Path.GetFileNameWithoutExtension(file);
            if (name == "Program") continue;
            if (types.Count != 1 || types[0] != name) problems.Add($"{file}: {string.Join(", ", types)}");

            var folder = Path.GetFileName(Path.GetDirectoryName(file)!);
            var isRoot = folder.StartsWith("BusinessSquare.");
            var declared = FileNamespace().Match(text).Groups[1].Value;
            if (!isRoot && !declared.EndsWith("." + folder)) problems.Add($"{file}: namespace {declared}");
        }
        Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
    }

    private static IEnumerable<string> SourceFiles()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(root.FullName, "BusinessSquare.sln"))) root = root.Parent!;
        var separator = Path.DirectorySeparatorChar;
        return Directory.EnumerateFiles(Path.Combine(root.FullName, "src"), "*.cs", SearchOption.AllDirectories)
            .Where(x => !new[] { "obj", "bin", "Migrations" }.Any(folder => x.Contains($"{separator}{folder}{separator}")));
    }

    [GeneratedRegex(@"^(?:public|internal)[\w ]*? (?:class|record|interface|enum|struct) (\w+)", RegexOptions.Multiline)]
    private static partial Regex TopLevelType();

    [GeneratedRegex(@"^namespace ([\w.]+);", RegexOptions.Multiline)]
    private static partial Regex FileNamespace();

    [GeneratedRegex("\"((?:common|auth|user|role|organization|tenant|property|building|floor|unit|owner|ownership|agreement)\\.[a-z0-9_]+)\"")]
    private static partial Regex ErrorCode();
}
