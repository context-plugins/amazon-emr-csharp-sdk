using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.SessionApi;

/// <summary>
/// The inputs of the GetSession operation.
/// </summary>
public sealed record GetSessionRequest
{
    public required XAmzTargetAmazonEmrSessionApi XAmzTarget { get; init; }
}
