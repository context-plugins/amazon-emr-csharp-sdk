using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Clusters;

/// <summary>
/// The inputs of the ModifyCluster operation.
/// </summary>
public sealed record ModifyClusterRequest
{
    public required XAmzTargetModifyCluster XAmzTarget { get; init; }
}
