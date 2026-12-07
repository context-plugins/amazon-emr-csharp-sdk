using System.Collections.Generic;

namespace AmazonEmr.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The ARN of resources.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The tag keys of the resources.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
