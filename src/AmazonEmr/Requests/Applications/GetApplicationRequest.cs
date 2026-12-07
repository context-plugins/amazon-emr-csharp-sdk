namespace AmazonEmr.Requests.Applications;

/// <summary>
/// The inputs of the GetApplication operation.
/// </summary>
public sealed record GetApplicationRequest
{
    /// <summary>
    /// The ID of the application that will be described.
    /// </summary>
    public required string ApplicationId { get; init; }
}
