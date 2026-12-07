using System;

namespace AmazonEmr.Requests.SecurityConfigurationApi;

/// <summary>
/// The inputs of the ListSecurityConfigurationsAmazonEmrSecurityConfigurationApi operation.
/// </summary>
public sealed record ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest
{
    /// <summary>
    /// The date and time after which the security configuration was created.
    /// </summary>
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>
    /// The date and time before which the security configuration was created.
    /// </summary>
    public DateTimeOffset? CreatedBefore { get; init; }

    /// <summary>
    /// The maximum number of security configurations the operation can list.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of security configurations to return.
    /// </summary>
    public string? NextToken { get; init; }
}
