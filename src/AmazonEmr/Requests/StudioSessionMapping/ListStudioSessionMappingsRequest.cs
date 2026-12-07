using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioSessionMapping;

/// <summary>
/// The inputs of the ListStudioSessionMappings operation.
/// </summary>
public sealed record ListStudioSessionMappingsRequest
{
    public required XAmzTargetListStudioSessionMappings XAmzTarget { get; init; }
}
