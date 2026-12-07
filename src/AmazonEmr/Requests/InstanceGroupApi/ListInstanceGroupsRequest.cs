using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.InstanceGroupApi;

/// <summary>
/// The inputs of the ListInstanceGroups operation.
/// </summary>
public sealed record ListInstanceGroupsRequest
{
    public required XAmzTargetListInstanceGroups XAmzTarget { get; init; }
}
