namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the GetSessionEndpointAmazonEmrOperationsApi operation.
/// </summary>
public sealed record GetSessionEndpointAmazonEmrOperationsApiRequest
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
