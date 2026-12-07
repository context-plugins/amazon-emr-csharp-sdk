using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.SecurityConfigurationApi;

/// <summary>
/// The inputs of the DescribeSecurityConfiguration operation.
/// </summary>
public sealed record DescribeSecurityConfigurationRequest
{
    public required XAmzTargetDescribeSecurityConfiguration XAmzTarget { get; init; }
}
