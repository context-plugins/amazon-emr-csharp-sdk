namespace AmazonEmr.Requests.Jobruns;

/// <summary>
/// The inputs of the GetJobRun operation.
/// </summary>
public sealed record GetJobRunRequest
{
    /// <summary>
    /// The ID of the application on which the job run is submitted.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The ID of the job run.
    /// </summary>
    public required string JobRunId { get; init; }

    /// <summary>
    /// An optimal parameter that indicates the amount of attempts for the job. If not specified, this value defaults to the attempt of the latest job.
    /// </summary>
    public int? Attempt { get; init; }
}
