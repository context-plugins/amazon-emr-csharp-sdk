using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record StartNotebookExecutionInput
{
    /// <summary>
    /// The unique identifier of the Amazon EMR Notebook to use for notebook execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EditorId")]
    public string? EditorId { get; init; }

    /// <summary>
    /// The path and file name of the notebook file for this execution, relative to the path specified for the Amazon EMR Notebook. For example, if you specify a path of s3://MyBucket/MyNotebooks when you create an Amazon EMR Notebook for a notebook with an ID of e-ABCDEFGHIJK1234567890ABCD (the EditorID of this request), and you specify a RelativePath of my_notebook_executions/notebook_execution.ipynb, the location of the file for the notebook execution is s3://MyBucket/MyNotebooks/e-ABCDEFGHIJK1234567890ABCD/my_notebook_executions/notebook_execution.ipynb.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelativePath")]
    public string? RelativePath { get; init; }

    /// <summary>
    /// An optional name for the notebook execution.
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

    [JsonPropertyName("ExecutionEngine")]
    public required ExecutionEngineConfig ExecutionEngine
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name or ARN of the IAM role that is used as the service role for Amazon EMR (the Amazon EMR role) for the notebook execution.
    /// </summary>
    [JsonPropertyName("ServiceRole")]
    public required string ServiceRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the Amazon EC2 security group to associate with the Amazon EMR Notebook for this notebook execution.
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
    public NotebookS3LocationFromInput? NotebookS3Location { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputNotebookS3Location")]
    public OutputNotebookS3LocationFromInput? OutputNotebookS3Location { get; init; }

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

    public virtual bool Equals(StartNotebookExecutionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EditorId.ValueEquals(other.EditorId)
            && RelativePath.ValueEquals(other.RelativePath)
            && NotebookExecutionName.ValueEquals(other.NotebookExecutionName)
            && NotebookParams.ValueEquals(other.NotebookParams)
            && ExecutionEngine.ValueEquals(other.ExecutionEngine)
            && ServiceRole.ValueEquals(other.ServiceRole)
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
        hash.AddValue(EditorId);
        hash.AddValue(RelativePath);
        hash.AddValue(NotebookExecutionName);
        hash.AddValue(NotebookParams);
        hash.AddValue(ExecutionEngine);
        hash.AddValue(ServiceRole);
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
