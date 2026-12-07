using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.StudioApi;

/// <summary>
/// The inputs of the DeleteStudio operation.
/// </summary>
public sealed record DeleteStudioRequest
{
    public required XAmzTargetDeleteStudio XAmzTarget { get; init; }
}
