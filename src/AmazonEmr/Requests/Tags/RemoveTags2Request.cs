using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Tags;

/// <summary>
/// The inputs of the RemoveTags2 operation.
/// </summary>
public sealed record RemoveTags2Request
{
    public required XAmzTargetRemoveTags XAmzTarget { get; init; }
}
