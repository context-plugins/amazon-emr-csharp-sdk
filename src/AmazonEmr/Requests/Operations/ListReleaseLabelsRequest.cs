using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the ListReleaseLabels operation.
/// </summary>
public sealed record ListReleaseLabelsRequest
{
    public required XAmzTargetListReleaseLabels XAmzTarget { get; init; }
}
