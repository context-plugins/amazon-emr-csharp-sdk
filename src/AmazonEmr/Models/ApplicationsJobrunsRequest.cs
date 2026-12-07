using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ApplicationsJobrunsRequest
{
    /// <summary>
    /// The client idempotency token of the job run to start. Its value must be unique for each request.
    /// </summary>
    [JsonPropertyName("clientToken")]
    public required string ClientToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The execution role ARN for the job run.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionIamPolicy")]
    public JobRunExecutionIamPolicy? ExecutionIamPolicy { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDriver")]
    public EmrServerlessJobDriver? JobDriver { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationOverrides")]
    public EmrServerlessConfigurationOverrides? ConfigurationOverrides { get; init; }

    /// <summary>
    /// The tags assigned to the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The maximum duration, in minutes, for the job run. If the job run exceeds this duration, Amazon EMR Serverless cancels it automatically. For BATCH mode job runs, the maximum value is 10080 minutes (7 days) starting with Amazon EMR release 7.11. Setting a value of 0 to disable the timeout is no longer supported for BATCH mode job runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionTimeoutMinutes")]
    public int? ExecutionTimeoutMinutes { get; init; }

    /// <summary>
    /// The optional job run name. This doesn't have to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The mode of the job run when it starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public string? Mode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retryPolicy")]
    public RetryPolicyModel? RetryPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationsJobrunsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && ExecutionIamPolicy.ValueEquals(other.ExecutionIamPolicy)
            && JobDriver.ValueEquals(other.JobDriver)
            && ConfigurationOverrides.ValueEquals(other.ConfigurationOverrides)
            && Tags.ValueEquals(other.Tags)
            && ExecutionTimeoutMinutes.ValueEquals(other.ExecutionTimeoutMinutes)
            && Name.ValueEquals(other.Name)
            && Mode.ValueEquals(other.Mode)
            && RetryPolicy.ValueEquals(other.RetryPolicy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(ExecutionIamPolicy);
        hash.AddValue(JobDriver);
        hash.AddValue(ConfigurationOverrides);
        hash.AddValue(Tags);
        hash.AddValue(ExecutionTimeoutMinutes);
        hash.AddValue(Name);
        hash.AddValue(Mode);
        hash.AddValue(RetryPolicy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
