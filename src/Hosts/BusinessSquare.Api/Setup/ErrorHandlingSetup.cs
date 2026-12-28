using BusinessSquare.Api.Errors;
using BusinessSquare.BuildingBlocks.Application.Errors;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

namespace BusinessSquare.Api.Setup;

/// <summary>Every kind of failure the API knows how to explain.</summary>
internal static class ErrorHandlingSetup
{
    public static IServiceCollection AddErrorHandling(this IServiceCollection services) => services
        .AddSingleton<IErrorTranslator, ApplicationErrorTranslator>()
        .AddSingleton<IErrorTranslator, ValidationErrorTranslator>()
        .AddSingleton<IErrorTranslator, RequestErrorTranslator>()
        .AddSingleton<IErrorTranslator, DatabaseErrorTranslator>()
        .AddSingleton<ErrorDescriber>();
}
