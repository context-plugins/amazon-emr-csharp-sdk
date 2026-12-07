using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the GetOnClusterAppUiPresignedUrl operation.
/// </summary>
public sealed record GetOnClusterAppUiPresignedUrlRequest
{
    public required XAmzTargetAmazonEmrOperationsApi XAmzTarget { get; init; }
}
