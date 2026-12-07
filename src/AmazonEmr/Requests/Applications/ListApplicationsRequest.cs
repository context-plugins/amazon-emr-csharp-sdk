using System.Collections.Generic;

namespace AmazonEmr.Requests.Applications;

/// <summary>
/// The inputs of the ListApplications operation.
/// </summary>
public sealed record ListApplicationsRequest
{
    /// <summary>
    /// The token for the next set of application results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of applications that can be listed.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// An optional filter for application states. Note that if this filter contains multiple states, the resulting list will be grouped by the state.
    /// </summary>
    public IReadOnlyList<string>? States { get; init; }
}
