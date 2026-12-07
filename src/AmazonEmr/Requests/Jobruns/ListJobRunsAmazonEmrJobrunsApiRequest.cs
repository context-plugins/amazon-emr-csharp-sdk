using System;
using System.Collections.Generic;

namespace AmazonEmr.Requests.Jobruns;

/// <summary>
/// The inputs of the ListJobRunsAmazonEmrJobrunsApi operation.
/// </summary>
public sealed record ListJobRunsAmazonEmrJobrunsApiRequest
{
    /// <summary>
    /// The ID of the application for which to list the job run.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The token for the next set of job run results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of job runs that can be listed.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The lower bound of the option to filter by creation date and time.
    /// </summary>
    public DateTimeOffset? CreatedAtAfter { get; init; }

    /// <summary>
    /// The upper bound of the option to filter by creation date and time.
    /// </summary>
    public DateTimeOffset? CreatedAtBefore { get; init; }

    /// <summary>
    /// An optional filter for job run states. Note that if this filter contains multiple states, the resulting list will be grouped by the state.
    /// </summary>
    public IReadOnlyList<string>? States { get; init; }

    /// <summary>
    /// The mode of the job runs to list.
    /// </summary>
    public string? Mode { get; init; }
}
