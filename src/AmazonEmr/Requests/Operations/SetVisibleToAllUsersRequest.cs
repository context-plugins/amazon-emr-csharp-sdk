using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the SetVisibleToAllUsers operation.
/// </summary>
public sealed record SetVisibleToAllUsersRequest
{
    public required XAmzTargetSetVisibleToAllUsers XAmzTarget { get; init; }
}
