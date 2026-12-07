using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.InstanceGroupApi;

/// <summary>
/// The inputs of the ModifyInstanceGroups operation.
/// </summary>
public sealed record ModifyInstanceGroupsRequest
{
    public required XAmzTargetModifyInstanceGroups XAmzTarget { get; init; }
}
