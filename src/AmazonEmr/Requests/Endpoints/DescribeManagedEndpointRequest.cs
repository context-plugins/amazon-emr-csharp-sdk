namespace AmazonEmr.Requests.Endpoints;

/// <summary>
/// The inputs of the DescribeManagedEndpoint operation.
/// </summary>
public sealed record DescribeManagedEndpointRequest
{
    /// <summary>
    /// This output displays ID of the managed endpoint.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The ID of the endpoint's virtual cluster.
    /// </summary>
    public required string VirtualClusterId { get; init; }
}
