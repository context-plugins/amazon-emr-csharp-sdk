using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioSessionMapping;

/// <summary>
/// The inputs of the GetStudioSessionMapping operation.
/// </summary>
public sealed record GetStudioSessionMappingRequest
{
    public required XAmzTargetGetStudioSessionMapping XAmzTarget { get; init; }
}
