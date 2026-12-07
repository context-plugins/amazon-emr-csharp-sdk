namespace AmazonEmr.Requests.VirtualClusters;

/// <summary>
/// The inputs of the DeleteVirtualCluster operation.
/// </summary>
public sealed record DeleteVirtualClusterRequest
{
    /// <summary>
    /// The ID of the virtual cluster that will be deleted.
    /// </summary>
    public required string Id { get; init; }
}
