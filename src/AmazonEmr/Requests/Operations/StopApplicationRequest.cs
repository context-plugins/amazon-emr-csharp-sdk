namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the StopApplication operation.
/// </summary>
public sealed record StopApplicationRequest
{
    /// <summary>
    /// The ID of the application to stop.
    /// </summary>
    public required string ApplicationId { get; init; }
}
