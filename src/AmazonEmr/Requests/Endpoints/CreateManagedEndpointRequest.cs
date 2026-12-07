using AmazonEmr.Models;

namespace AmazonEmr.Requests.Endpoints;

/// <summary>
/// The inputs of the CreateManagedEndpoint operation.
/// </summary>
public sealed record CreateManagedEndpointRequest
{
    /// <summary>
    /// The ID of the virtual cluster for which a managed endpoint is created.
    /// </summary>
    public required string VirtualClusterId { get; init; }

    public VirtualclustersEndpointsRequest? Body { get; init; }
}
