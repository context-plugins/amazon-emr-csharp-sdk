using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.InstanceGroupApi;

/// <summary>
/// The inputs of the AddInstanceGroups operation.
/// </summary>
public sealed record AddInstanceGroupsRequest
{
    public required XAmzTargetAmazonEmrInstanceGroupApi XAmzTarget { get; init; }
}
