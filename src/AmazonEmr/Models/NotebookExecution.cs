using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record NotebookExecution
{
    /// <summary>
    /// The unique identifier of a notebook execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotebookExecutionId")]
    public string? NotebookExecutionId { get; init; }

    /// <summary>
    /// The unique identifier of the Amazon EMR Notebook that is used for the notebook execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EditorId")]
    public string? EditorId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionEngine")]
    public ExecutionEngineConfig? ExecutionEngine { get; init; }

    /// <summary>
    /// A name for the notebook execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotebookExecutionName")]
    public string? NotebookExecutionName { get; init; }

    /// <summary>
    /// Input parameters in JSON format passed to the Amazon EMR Notebook at runtime for execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotebookParams")]
    public string? NotebookParams { get; init; }

    /// <summary>
    /// The status of the notebook execution. START_PENDING indicates that the cluster has received the execution request but execution has not begun. STARTING indicates that the execution is starting on the cluster. RUNNING indicates that the execution is being processed by the cluster. FINISHING indicates that execution processing is in the final stages. FINISHED indicates that the execution has completed without error. FAILING indicates that the execution is failing and will not finish successfully. FAILED indicates that the execution failed. STOP_PENDING indicates that the cluster has received a S
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    /// <summary>
    /// The timestamp when notebook execution started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The timestamp when notebook execution ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the notebook execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The location of the notebook execution's output file in Amazon S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputNotebookURI")]
    public string? OutputNotebookUri { get; init; }

    /// <summary>
    /// The reason for the latest status change of the notebook execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastStateChangeReason")]
    public string? LastStateChangeReason { get; init; }

    /// <summary>
    /// The unique identifier of the Amazon EC2 security group associated with the Amazon EMR Notebook instance. For more information see Specifying Amazon EC2 Security Groups for Amazon EMR Notebooks in the Amazon EMR Management Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotebookInstanceSecurityGroupId")]
    public string? NotebookInstanceSecurityGroupId { get; init; }

    /// <summary>
    /// A list of tags associated with a notebook execution. Tags are user-defined key-value pairs that consist of a required key string with a maximum of 128 characters and an optional value string with a maximum of 256 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NotebookS3Location")]
    public NotebookS3LocationForOutput? NotebookS3Location { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputNotebookS3Location")]
    public OutputNotebookS3LocationForOutput? OutputNotebookS3Location { get; init; }

    /// <summary>
    /// The output format for the notebook execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputNotebookFormat")]
    public OutputNotebookFormat? OutputNotebookFormat { get; init; }

    /// <summary>
    /// The environment variables associated with the notebook execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnvironmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NotebookExecution? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NotebookExecutionId.ValueEquals(other.NotebookExecutionId)
            && EditorId.ValueEquals(other.EditorId)
            && ExecutionEngine.ValueEquals(other.ExecutionEngine)
            && NotebookExecutionName.ValueEquals(other.NotebookExecutionName)
            && NotebookParams.ValueEquals(other.NotebookParams)
            && Status.ValueEquals(other.Status)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Arn.ValueEquals(other.Arn)
            && OutputNotebookUri.ValueEquals(other.OutputNotebookUri)
            && LastStateChangeReason.ValueEquals(other.LastStateChangeReason)
            && NotebookInstanceSecurityGroupId.ValueEquals(other.NotebookInstanceSecurityGroupId)
            && Tags.ValueEquals(other.Tags)
            && NotebookS3Location.ValueEquals(other.NotebookS3Location)
            && OutputNotebookS3Location.ValueEquals(other.OutputNotebookS3Location)
            && OutputNotebookFormat.ValueEquals(other.OutputNotebookFormat)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NotebookExecutionId);
        hash.AddValue(EditorId);
        hash.AddValue(ExecutionEngine);
        hash.AddValue(NotebookExecutionName);
        hash.AddValue(NotebookParams);
        hash.AddValue(Status);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Arn);
        hash.AddValue(OutputNotebookUri);
        hash.AddValue(LastStateChangeReason);
        hash.AddValue(NotebookInstanceSecurityGroupId);
        hash.AddValue(Tags);
        hash.AddValue(NotebookS3Location);
        hash.AddValue(OutputNotebookS3Location);
        hash.AddValue(OutputNotebookFormat);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
