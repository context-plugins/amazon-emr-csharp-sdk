using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the ListBootstrapActions operation.
/// </summary>
public sealed record ListBootstrapActionsRequest
{
    public required XAmzTargetListBootstrapActions XAmzTarget { get; init; }
}
