using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioSessionMapping;

/// <summary>
/// The inputs of the DeleteStudioSessionMapping operation.
/// </summary>
public sealed record DeleteStudioSessionMappingRequest
{
    public required XAmzTargetDeleteStudioSessionMapping XAmzTarget { get; init; }
}
