using AmazonEmr.Models.Enums;

namespace AmazonEmr.Requests.NotebookExecutionApi;

/// <summary>
/// The inputs of the DescribeNotebookExecution operation.
/// </summary>
public sealed record DescribeNotebookExecutionRequest
{
    public required XAmzTargetAmazonEmrNotebookExecutionApi XAmzTarget { get; init; }
}
