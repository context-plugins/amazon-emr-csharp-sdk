using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Clusters;

/// <summary>
/// The inputs of the DescribeCluster operation.
/// </summary>
public sealed record DescribeClusterRequest
{
    public required XAmzTargetAmazonEmrClustersApi XAmzTarget { get; init; }
}
