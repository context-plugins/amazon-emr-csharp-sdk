using AmazonEmr.Models;

namespace AmazonEmr.Requests.SessionApi;

/// <summary>
/// The inputs of the StartSessionAmazonEmrSessionApi operation.
/// </summary>
public sealed record StartSessionAmazonEmrSessionApiRequest
{
    /// <summary>
    /// The ID of the application on which to start the session.
    /// </summary>
    public required string ApplicationId { get; init; }

    public ApplicationsSessionsRequest? Body { get; init; }
}
