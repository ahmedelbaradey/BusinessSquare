using System.Globalization;
using System.Reflection;
using BusinessSquare.Api.Validation;
using BusinessSquare.BuildingBlocks.Application.Validation;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

public class ValidationMessageTests
{
    private static readonly string[] Modules = ["Identity", "Organizations", "Tenancy", "Property", "Inventory", "Ownership", "Leasing"];
    private static readonly ResourceLanguageManager Messages = new();

    /// <summary>Without this, a new kind of rule would answer with a vague message instead of failing here.</summary>
    [Fact]
    public void Every_rule_of_every_validator_has_a_message_of_its_own()
    {
        var checkedRules = 0;
        foreach (var type in Modules.SelectMany(x => Assembly.Load($"BusinessSquare.Modules.{x}.Application").GetTypes())
                     .Where(x => x is { IsClass: true, IsAbstract: false } && x.IsAssignableTo(typeof(IValidator))))
        {
            var validator = (IValidator)Activator.CreateInstance(type, nonPublic: true)!;
            foreach (var component in validator.CreateDescriptor().Rules.SelectMany(x => x.Components).Where(x => !x.Validator.Name.StartsWith("Child")))
            {
                Assert.True(component.ErrorCode is not null || BuiltInRuleCodes.Knows(component.Validator.Name), $"{type.Name}: {component.Validator.Name}");
                var code = component.ErrorCode ?? BuiltInRuleCodes.CodeOf(component.Validator.Name);
                Assert.Contains(Messages.GetString(code, new CultureInfo("ar")), x => x is >= '\u0600' and <= '\u06ff');
                Assert.Contains(Messages.GetString(code, new CultureInfo("en")), char.IsAsciiLetter);
                checkedRules++;
            }
        }
        Assert.True(checkedRules > 100, $"only {checkedRules} rules found");
    }

    [Theory]
    [InlineData("NotEmptyValidator", "ar", "هذا الحقل مطلوب.")]
    [InlineData("NotEmptyValidator", "ar-EG", "هذا الحقل مطلوب.")]
    [InlineData("NotEmptyValidator", "en", "This field is required.")]
    [InlineData(ValidationErrorCodes.CodeFormat, "ar", "استخدم حروفًا إنجليزية وأرقامًا وشرطات فقط.")]
    public void Messages_come_from_the_resources(string rule, string language, string expected) =>
        Assert.Equal(expected, Messages.GetString(rule, new CultureInfo(language)));
}
