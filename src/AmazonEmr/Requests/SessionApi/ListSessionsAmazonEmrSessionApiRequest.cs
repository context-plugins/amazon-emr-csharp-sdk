using System;
using System.Collections.Generic;

namespace AmazonEmr.Requests.SessionApi;

/// <summary>
/// The inputs of the ListSessionsAmazonEmrSessionApi operation.
/// </summary>
public sealed record ListSessionsAmazonEmrSessionApiRequest
{
    /// <summary>
    /// The ID of the application to list sessions for.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The token for the next set of session results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of sessions to return in each page of results.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// An optional filter for session states. Note that if this filter contains multiple states, the resulting list will be grouped by the state.
    /// </summary>
    public IReadOnlyList<string>? States { get; init; }

    /// <summary>
    /// The lower bound of the option to filter by creation date and time.
    /// </summary>
    public DateTimeOffset? CreatedAtAfter { get; init; }

    /// <summary>
    /// The upper bound of the option to filter by creation date and time.
    /// </summary>
    public DateTimeOffset? CreatedAtBefore { get; init; }
}
