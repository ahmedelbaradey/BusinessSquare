using System.Net;
using System.Text.Json;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;

namespace BusinessSquare.Api.Errors;

/// <summary>Input that was read but is not acceptable, field by field.</summary>
internal sealed class ValidationErrorTranslator : IErrorTranslator
{
    public ErrorDescription? Translate(Exception exception) => exception is not ValidationException e
        ? null
        : new ErrorDescription(HttpStatusCode.UnprocessableEntity, CommonErrorCodes.ValidationFailed)
        {
            Fields = [.. e.Errors.Select(x => new FieldError(ToCamelCase(x.PropertyName), x.ErrorCode, x.ErrorMessage))]
        };

    private static string ToCamelCase(string path) => string.Join('.', path.Split('.').Select(JsonNamingPolicy.CamelCase.ConvertName));
}
