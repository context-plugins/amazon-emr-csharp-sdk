using AmazonEmr.Models;

namespace AmazonEmr.Requests.Jobruns;

/// <summary>
/// The inputs of the StartJobRun operation.
/// </summary>
public sealed record StartJobRunRequest
{
    /// <summary>
    /// The virtual cluster ID for which the job run request is submitted.
    /// </summary>
    public required string VirtualClusterId { get; init; }

    public VirtualclustersJobrunsRequest? Body { get; init; }
}
