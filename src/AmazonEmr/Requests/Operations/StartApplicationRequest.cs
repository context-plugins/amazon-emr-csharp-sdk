namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the StartApplication operation.
/// </summary>
public sealed record StartApplicationRequest
{
    /// <summary>
    /// The ID of the application to start.
    /// </summary>
    public required string ApplicationId { get; init; }
}
