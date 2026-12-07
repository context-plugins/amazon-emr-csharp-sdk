namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the ListJobRunAttempts operation.
/// </summary>
public sealed record ListJobRunAttemptsRequest
{
    /// <summary>
    /// The ID of the application for which to list job runs.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The ID of the job run to list.
    /// </summary>
    public required string JobRunId { get; init; }

    /// <summary>
    /// The token for the next set of job run attempt results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of job run attempts to list.
    /// </summary>
    public int? MaxResults { get; init; }
}
