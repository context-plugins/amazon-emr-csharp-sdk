using System;
using System.Collections.Generic;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Endpoints;

/// <summary>
/// The inputs of the ListManagedEndpoints operation.
/// </summary>
public sealed record ListManagedEndpointsRequest
{
    /// <summary>
    /// The ID of the virtual cluster.
    /// </summary>
    public required string VirtualClusterId { get; init; }

    /// <summary>
    /// The date and time before which the endpoints are created.
    /// </summary>
    public DateTimeOffset? CreatedBefore { get; init; }

    /// <summary>
    /// The date and time after which the endpoints are created.
    /// </summary>
    public DateTimeOffset? CreatedAfter { get; init; }

    /// <summary>
    /// The types of the managed endpoints.
    /// </summary>
    public IReadOnlyList<string>? Types { get; init; }

    /// <summary>
    /// The states of the managed endpoints.
    /// </summary>
    public IReadOnlyList<StateListManagedEndpoints>? States { get; init; }

    /// <summary>
    /// The maximum number of managed endpoints that can be listed.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of managed endpoints to return.
    /// </summary>
    public string? NextToken { get; init; }
}
