using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the GetBlockPublicAccessConfiguration operation.
/// </summary>
public sealed record GetBlockPublicAccessConfigurationRequest
{
    public required XAmzTargetGetBlockPublicAccessConfiguration XAmzTarget { get; init; }
}
