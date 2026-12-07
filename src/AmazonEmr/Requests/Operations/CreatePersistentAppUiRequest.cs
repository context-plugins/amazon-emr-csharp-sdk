using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the CreatePersistentAppUi operation.
/// </summary>
public sealed record CreatePersistentAppUiRequest
{
    public required XAmzTargetCreatePersistentAppUi XAmzTarget { get; init; }
}
