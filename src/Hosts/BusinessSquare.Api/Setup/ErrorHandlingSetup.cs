using BusinessSquare.Api.Errors;

namespace BusinessSquare.Api.Setup;

/// <summary>Every kind of failure the API knows how to explain.</summary>
internal static class ErrorHandlingSetup
{
    public static IServiceCollection AddErrorHandling(this IServiceCollection services) => services
        .AddSingleton<IErrorTranslator, ApplicationErrorTranslator>()
        .AddSingleton<IErrorTranslator, FailedResponseTranslator>()
        .AddSingleton<IErrorTranslator, ValidationErrorTranslator>()
        .AddSingleton<IErrorTranslator, RequestErrorTranslator>()
        .AddSingleton<IErrorTranslator, DatabaseErrorTranslator>()
        .AddSingleton<ErrorDescriber>();
}
