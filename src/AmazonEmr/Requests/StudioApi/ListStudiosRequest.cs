using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioApi;

/// <summary>
/// The inputs of the ListStudios operation.
/// </summary>
public sealed record ListStudiosRequest
{
    public required XAmzTargetListStudios XAmzTarget { get; init; }
}
