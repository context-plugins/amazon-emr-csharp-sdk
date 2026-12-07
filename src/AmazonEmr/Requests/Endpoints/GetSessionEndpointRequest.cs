namespace AmazonEmr.Requests.Endpoints;

/// <summary>
/// The inputs of the GetSessionEndpoint operation.
/// </summary>
public sealed record GetSessionEndpointRequest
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
