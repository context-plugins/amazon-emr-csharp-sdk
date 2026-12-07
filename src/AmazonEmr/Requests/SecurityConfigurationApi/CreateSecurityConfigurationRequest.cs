using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.SecurityConfigurationApi;

/// <summary>
/// The inputs of the CreateSecurityConfiguration operation.
/// </summary>
public sealed record CreateSecurityConfigurationRequest
{
    public required XAmzTargetAmazonEmrSecurityConfigurationApi XAmzTarget { get; init; }
}
