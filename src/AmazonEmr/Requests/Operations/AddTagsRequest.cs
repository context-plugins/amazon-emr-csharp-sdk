using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the AddTags operation.
/// </summary>
public sealed record AddTagsRequest
{
    public required XAmzTargetAddTags XAmzTarget { get; init; }
}
