using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the GetSessionEndpoint2 operation.
/// </summary>
public sealed record GetSessionEndpoint2Request
{
    public required XAmzTargetGetSessionEndpoint XAmzTarget { get; init; }
}
