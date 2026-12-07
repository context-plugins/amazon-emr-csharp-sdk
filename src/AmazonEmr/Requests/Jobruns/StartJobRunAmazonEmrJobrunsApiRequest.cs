using AmazonEmr.Models;

namespace AmazonEmr.Requests.Jobruns;

/// <summary>
/// The inputs of the StartJobRunAmazonEmrJobrunsApi operation.
/// </summary>
public sealed record StartJobRunAmazonEmrJobrunsApiRequest
{
    /// <summary>
    /// The ID of the application on which to run the job.
    /// </summary>
    public required string ApplicationId { get; init; }

    public ApplicationsJobrunsRequest? Body { get; init; }
}
