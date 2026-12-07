using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioSessionMapping;

/// <summary>
/// The inputs of the CreateStudioSessionMapping operation.
/// </summary>
public sealed record CreateStudioSessionMappingRequest
{
    public required XAmzTargetAmazonEmrStudioSessionMappingApi XAmzTarget { get; init; }
}
