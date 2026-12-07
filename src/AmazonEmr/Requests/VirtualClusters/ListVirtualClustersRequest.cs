using System;
using System.Collections.Generic;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.VirtualClusters;

/// <summary>
/// The inputs of the ListVirtualClusters operation.
/// </summary>
public sealed record ListVirtualClustersRequest
{
    /// <summary>
    /// The container provider ID of the virtual cluster.
    /// </summary>
    public string? ContainerProviderId { get; init; }

    /// <summary>
    /// The container provider type of the virtual cluster. Amazon EKS is the only supported type as of now.
    /// </summary>
    public ContainerProviderType? ContainerProviderType { get; init; }

    /// <summary>
    /// The date and time after which the virtual clusters are created.
    /// </summary>
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>
    /// The date and time before which the virtual clusters are created.
    /// </summary>
    public DateTimeOffset? CreatedBefore { get; init; }

    /// <summary>
    /// The states of the requested virtual clusters.
    /// </summary>
    public IReadOnlyList<StateListVirtualClusters>? States { get; init; }

    /// <summary>
    /// The maximum number of virtual clusters that can be listed.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of virtual clusters to return.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// Optional Boolean that specifies whether the operation should return the virtual clusters that have the access entry integration enabled or disabled. If not specified, the operation returns all applicable virtual clusters.
    /// </summary>
    public bool? EksAccessEntryIntegrated { get; init; }
}
