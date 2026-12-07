namespace AmazonEmr.Requests.Applications;

/// <summary>
/// The inputs of the DeleteApplication operation.
/// </summary>
public sealed record DeleteApplicationRequest
{
    /// <summary>
    /// The ID of the application that will be deleted.
    /// </summary>
    public required string ApplicationId { get; init; }
}
