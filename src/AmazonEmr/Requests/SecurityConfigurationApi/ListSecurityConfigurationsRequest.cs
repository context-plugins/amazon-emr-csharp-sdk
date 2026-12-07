using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.SecurityConfigurationApi;

/// <summary>
/// The inputs of the ListSecurityConfigurations operation.
/// </summary>
public sealed record ListSecurityConfigurationsRequest
{
    public required XAmzTargetListSecurityConfigurations XAmzTarget { get; init; }
}
