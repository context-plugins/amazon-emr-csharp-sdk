namespace AmazonEmr.Requests.SessionApi;

/// <summary>
/// The inputs of the TerminateSession2 operation.
/// </summary>
public sealed record TerminateSession2Request
{
    /// <summary>
    /// The ID of the application that the session belongs to.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The ID of the session to terminate.
    /// </summary>
    public required string SessionId { get; init; }
}
