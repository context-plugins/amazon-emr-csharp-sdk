using AmazonEmr.Models;

namespace AmazonEmr.Requests.Applications;

/// <summary>
/// The inputs of the UpdateApplication operation.
/// </summary>
public sealed record UpdateApplicationRequest
{
    /// <summary>
    /// The ID of the application to update.
    /// </summary>
    public required string ApplicationId { get; init; }

    public ApplicationsRequestUpdateApplication? Body { get; init; }
}
