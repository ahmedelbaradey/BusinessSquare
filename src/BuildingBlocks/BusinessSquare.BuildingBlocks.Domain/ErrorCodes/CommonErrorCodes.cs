namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Failures any request can meet. Each code is also the key of its message in SharedResources.</summary>
public static class CommonErrorCodes
{
    public const string ValidationFailed = "common.validation_failed";
    public const string InvalidRequest = "common.invalid_request";
    public const string ServerError = "common.server_error";
    public const string Forbidden = "common.forbidden";
    public const string NotFound = "common.not_found";
    public const string TooManyRequests = "common.too_many_requests";
    public const string ConcurrencyConflict = "common.concurrency_conflict";
    public const string Duplicate = "common.duplicate";
    public const string InUse = "common.in_use";
    public const string InvalidData = "common.invalid_data";
    public const string InvalidCharacters = "common.invalid_characters";
    public const string TryAgain = "common.try_again";
    public const string ServiceUnavailable = "common.service_unavailable";
    public const string StorageUnavailable = "common.storage_unavailable";
    public const string RequestTooLarge = "common.request_too_large";
    public const string UnsupportedMediaType = "common.unsupported_media_type";
    public const string MethodNotAllowed = "common.method_not_allowed";
}
