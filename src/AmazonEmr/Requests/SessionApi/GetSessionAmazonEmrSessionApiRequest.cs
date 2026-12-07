namespace AmazonEmr.Requests.SessionApi;

/// <summary>
/// The inputs of the GetSessionAmazonEmrSessionApi operation.
/// </summary>
public sealed record GetSessionAmazonEmrSessionApiRequest
{
    /// <summary>
    /// The ID of the application that the session belongs to.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The ID of the session.
    /// </summary>
    public required string SessionId { get; init; }
}
