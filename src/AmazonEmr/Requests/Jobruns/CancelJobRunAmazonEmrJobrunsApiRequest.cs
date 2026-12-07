namespace AmazonEmr.Requests.Jobruns;

/// <summary>
/// The inputs of the CancelJobRunAmazonEmrJobrunsApi operation.
/// </summary>
public sealed record CancelJobRunAmazonEmrJobrunsApiRequest
{
    /// <summary>
    /// The ID of the application on which the job run will be canceled.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The ID of the job run to cancel.
    /// </summary>
    public required string JobRunId { get; init; }

    /// <summary>
    /// The duration in seconds to wait before forcefully terminating the job after cancellation is requested.
    /// </summary>
    public int? ShutdownGracePeriodInSeconds { get; init; }
}
