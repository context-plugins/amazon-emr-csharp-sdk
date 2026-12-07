using AmazonEmr.Models;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the GetManagedEndpointSessionCredentials operation.
/// </summary>
public sealed record GetManagedEndpointSessionCredentialsRequest
{
    /// <summary>
    /// The ARN of the managed endpoint for which the request is submitted.
    /// </summary>
    public required string EndpointIdentifier { get; init; }

    /// <summary>
    /// The ARN of the Virtual Cluster which the Managed Endpoint belongs to.
    /// </summary>
    public required string VirtualClusterIdentifier { get; init; }

    public VirtualclustersEndpointsCredentialsRequest? Body { get; init; }
}
