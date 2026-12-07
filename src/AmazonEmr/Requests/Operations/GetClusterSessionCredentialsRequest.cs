using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the GetClusterSessionCredentials operation.
/// </summary>
public sealed record GetClusterSessionCredentialsRequest
{
    public required XAmzTargetGetClusterSessionCredentials XAmzTarget { get; init; }
}
