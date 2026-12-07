using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.NotebookExecutionApi;

/// <summary>
/// The inputs of the ListNotebookExecutions operation.
/// </summary>
public sealed record ListNotebookExecutionsRequest
{
    public required XAmzTargetListNotebookExecutions XAmzTarget { get; init; }
}
