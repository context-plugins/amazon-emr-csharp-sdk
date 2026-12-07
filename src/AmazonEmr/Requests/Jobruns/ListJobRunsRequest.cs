using System;
using System.Collections.Generic;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Jobruns;

/// <summary>
/// The inputs of the ListJobRuns operation.
/// </summary>
public sealed record ListJobRunsRequest
{
    /// <summary>
    /// The ID of the virtual cluster for which to list the job run.
    /// </summary>
    public required string VirtualClusterId { get; init; }

    /// <summary>
    /// The date and time before which the job runs were submitted.
    /// </summary>
    public DateTimeOffset? CreatedBefore { get; init; }

    /// <summary>
    /// The date and time after which the job runs were submitted.
    /// </summary>
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>
    /// The name of the job run.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The states of the job run.
    /// </summary>
    public IReadOnlyList<StateListJobRuns>? States { get; init; }

    /// <summary>
    /// The maximum number of job runs that can be listed.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of job runs to return.
    /// </summary>
    public string? NextToken { get; init; }
}
