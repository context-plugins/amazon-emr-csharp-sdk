using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioApi;

/// <summary>
/// The inputs of the CreateStudio operation.
/// </summary>
public sealed record CreateStudioRequest
{
    public required XAmzTargetAmazonEmrStudioApi XAmzTarget { get; init; }
}
