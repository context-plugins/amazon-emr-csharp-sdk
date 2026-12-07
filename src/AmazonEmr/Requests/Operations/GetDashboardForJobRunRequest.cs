namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the GetDashboardForJobRun operation.
/// </summary>
public sealed record GetDashboardForJobRunRequest
{
    /// <summary>
    /// The ID of the application.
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

    /// <summary>
    /// Allows access to system profile logs for Lake Formation-enabled jobs. Default is false.
    /// </summary>
    public bool? AccessSystemProfileLogs { get; init; }
}
