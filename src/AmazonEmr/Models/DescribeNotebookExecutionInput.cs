using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record DescribeNotebookExecutionInput
{
    /// <summary>
    /// The unique identifier of the notebook execution.
    /// </summary>
    [JsonPropertyName("NotebookExecutionId")]
    public required string NotebookExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
