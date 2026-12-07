namespace AmazonEmr.Requests.Jobruns;

/// <summary>
/// The inputs of the CancelJobRun operation.
/// </summary>
public sealed record CancelJobRunRequest
{
    /// <summary>
    /// The ID of the job run to cancel.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The ID of the virtual cluster for which the job run will be canceled.
    /// </summary>
    public required string VirtualClusterId { get; init; }
}
