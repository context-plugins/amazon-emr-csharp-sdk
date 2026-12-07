namespace AmazonEmr.Requests.VirtualClusters;

/// <summary>
/// The inputs of the DescribeVirtualCluster operation.
/// </summary>
public sealed record DescribeVirtualClusterRequest
{
    /// <summary>
    /// The ID of the virtual cluster that will be described.
    /// </summary>
    public required string Id { get; init; }
}
