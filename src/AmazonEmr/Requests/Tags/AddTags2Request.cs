using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Tags;

/// <summary>
/// The inputs of the AddTags2 operation.
/// </summary>
public sealed record AddTags2Request
{
    public required XAmzTargetAddTags XAmzTarget { get; init; }
}
