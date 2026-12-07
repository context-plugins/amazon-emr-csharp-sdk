using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the DescribePersistentAppUi operation.
/// </summary>
public sealed record DescribePersistentAppUiRequest
{
    public required XAmzTargetDescribePersistentAppUi XAmzTarget { get; init; }
}
