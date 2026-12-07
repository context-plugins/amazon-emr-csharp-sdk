using AmazonEmr.Models;

namespace AmazonEmr.Requests.VirtualClusters;

/// <summary>
/// The inputs of the UpdateVirtualCluster operation.
/// </summary>
public sealed record UpdateVirtualClusterRequest
{
    /// <summary>
    /// The ID of the virtual cluster to update.
    /// </summary>
    public required string Id { get; init; }

    public VirtualclustersRequestUpdateVirtualCluster? Body { get; init; }
}
