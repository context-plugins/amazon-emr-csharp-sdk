using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the ListSupportedInstanceTypes operation.
/// </summary>
public sealed record ListSupportedInstanceTypesRequest
{
    public required XAmzTargetListSupportedInstanceTypes XAmzTarget { get; init; }
}
