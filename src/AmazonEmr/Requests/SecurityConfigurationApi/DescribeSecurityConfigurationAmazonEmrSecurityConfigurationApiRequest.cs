namespace AmazonEmr.Requests.SecurityConfigurationApi;

/// <summary>
/// The inputs of the DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApi operation.
/// </summary>
public sealed record DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest
{
    /// <summary>
    /// The ID of the security configuration.
    /// </summary>
    public required string Id { get; init; }
}
