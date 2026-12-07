using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the PutBlockPublicAccessConfiguration operation.
/// </summary>
public sealed record PutBlockPublicAccessConfigurationRequest
{
    public required XAmzTargetPutBlockPublicAccessConfiguration XAmzTarget { get; init; }
}
