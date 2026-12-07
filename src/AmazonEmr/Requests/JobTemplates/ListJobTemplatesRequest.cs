using System;

namespace AmazonEmr.Requests.JobTemplates;

/// <summary>
/// The inputs of the ListJobTemplates operation.
/// </summary>
public sealed record ListJobTemplatesRequest
{
    /// <summary>
    /// The date and time after which the job templates were created.
    /// </summary>
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>
    /// The date and time before which the job templates were created.
    /// </summary>
    public DateTimeOffset? CreatedBefore { get; init; }

    /// <summary>
    /// The maximum number of job templates that can be listed.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of job templates to return.
    /// </summary>
    public string? NextToken { get; init; }
}
