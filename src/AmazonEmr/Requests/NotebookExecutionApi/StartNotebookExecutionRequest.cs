using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.NotebookExecutionApi;

/// <summary>
/// The inputs of the StartNotebookExecution operation.
/// </summary>
public sealed record StartNotebookExecutionRequest
{
    public required XAmzTargetStartNotebookExecution XAmzTarget { get; init; }
}
