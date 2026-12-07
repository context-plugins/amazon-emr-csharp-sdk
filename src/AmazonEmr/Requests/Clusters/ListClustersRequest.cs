using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Clusters;

/// <summary>
/// The inputs of the ListClusters operation.
/// </summary>
public sealed record ListClustersRequest
{
    public required XAmzTargetListClusters XAmzTarget { get; init; }
}
