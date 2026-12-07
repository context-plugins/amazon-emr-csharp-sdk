using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioSessionMapping;

/// <summary>
/// The inputs of the UpdateStudioSessionMapping operation.
/// </summary>
public sealed record UpdateStudioSessionMappingRequest
{
    public required XAmzTargetUpdateStudioSessionMapping XAmzTarget { get; init; }
}
