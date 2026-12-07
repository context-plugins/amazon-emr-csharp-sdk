using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the GetPersistentAppUiPresignedUrl operation.
/// </summary>
public sealed record GetPersistentAppUiPresignedUrlRequest
{
    public required XAmzTargetGetPersistentAppUiPresignedUrl XAmzTarget { get; init; }
}
