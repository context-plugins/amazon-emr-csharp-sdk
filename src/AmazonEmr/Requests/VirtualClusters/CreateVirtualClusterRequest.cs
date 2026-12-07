using AmazonEmr.Models;

namespace AmazonEmr.Requests.VirtualClusters;

/// <summary>
/// The inputs of the CreateVirtualCluster operation.
/// </summary>
public sealed record CreateVirtualClusterRequest
{
    public VirtualclustersRequest? Body { get; init; }
}
