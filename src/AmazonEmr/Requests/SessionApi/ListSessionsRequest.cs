using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.SessionApi;

/// <summary>
/// The inputs of the ListSessions operation.
/// </summary>
public sealed record ListSessionsRequest
{
    public required XAmzTargetListSessions XAmzTarget { get; init; }
}
