using AmazonEmr.Models;

namespace AmazonEmr.Requests.SecurityConfigurationApi;

/// <summary>
/// The inputs of the CreateSecurityConfigurationAmazonEmrSecurityConfigurationApi operation.
/// </summary>
public sealed record CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest
{
    public SecurityconfigurationsRequest? Body { get; init; }
}
