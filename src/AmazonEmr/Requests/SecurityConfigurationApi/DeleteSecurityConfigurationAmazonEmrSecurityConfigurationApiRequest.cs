namespace AmazonEmr.Requests.SecurityConfigurationApi;

/// <summary>
/// The inputs of the DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApi operation.
/// </summary>
public sealed record DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest
{
    /// <summary>
    /// The ID of the security configuration to delete.
    /// </summary>
    public required string Id { get; init; }
}
