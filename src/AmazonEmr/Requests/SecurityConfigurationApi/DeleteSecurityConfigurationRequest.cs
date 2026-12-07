using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.SecurityConfigurationApi;

/// <summary>
/// The inputs of the DeleteSecurityConfiguration operation.
/// </summary>
public sealed record DeleteSecurityConfigurationRequest
{
    public required XAmzTargetDeleteSecurityConfiguration XAmzTarget { get; init; }
}
