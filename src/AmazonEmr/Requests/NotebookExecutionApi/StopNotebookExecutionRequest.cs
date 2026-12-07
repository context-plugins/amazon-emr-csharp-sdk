using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.NotebookExecutionApi;

/// <summary>
/// The inputs of the StopNotebookExecution operation.
/// </summary>
public sealed record StopNotebookExecutionRequest
{
    public required XAmzTargetStopNotebookExecution XAmzTarget { get; init; }
}
