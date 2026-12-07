namespace AmazonEmr.Requests.Jobruns;

/// <summary>
/// The inputs of the DescribeJobRun operation.
/// </summary>
public sealed record DescribeJobRunRequest
{
    /// <summary>
    /// The ID of the job run request.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The ID of the virtual cluster for which the job run is submitted.
    /// </summary>
    public required string VirtualClusterId { get; init; }
}
