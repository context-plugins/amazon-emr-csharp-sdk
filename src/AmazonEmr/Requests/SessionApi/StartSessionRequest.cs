using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.SessionApi;

/// <summary>
/// The inputs of the StartSession operation.
/// </summary>
public sealed record StartSessionRequest
{
    public required XAmzTargetStartSession XAmzTarget { get; init; }
}
