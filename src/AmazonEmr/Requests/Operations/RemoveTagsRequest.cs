using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the RemoveTags operation.
/// </summary>
public sealed record RemoveTagsRequest
{
    public required XAmzTargetRemoveTags XAmzTarget { get; init; }
}
