using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record VirtualclustersJobrunsRequest
{
    /// <summary>
    /// The name of the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The client idempotency token of the job run request.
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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The Amazon EMR release version to use for the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("releaseLabel")]
    public string? ReleaseLabel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDriver")]
    public JobDriver? JobDriver { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationOverrides")]
    public ConfigurationOverrides? ConfigurationOverrides { get; init; }

    /// <summary>
    /// The tags assigned to job runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The job template ID to be used to start the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateId")]
    public string? JobTemplateId { get; init; }

    /// <summary>
    /// The values of job template parameters to start a job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTemplateParameters")]
    public IReadOnlyDictionary<string, string>? JobTemplateParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retryPolicyConfiguration")]
    public RetryPolicyConfiguration? RetryPolicyConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VirtualclustersJobrunsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ClientToken.ValueEquals(other.ClientToken)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && JobDriver.ValueEquals(other.JobDriver)
            && ConfigurationOverrides.ValueEquals(other.ConfigurationOverrides)
            && Tags.ValueEquals(other.Tags)
            && JobTemplateId.ValueEquals(other.JobTemplateId)
            && JobTemplateParameters.ValueEquals(other.JobTemplateParameters)
            && RetryPolicyConfiguration.ValueEquals(other.RetryPolicyConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ClientToken);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(JobDriver);
        hash.AddValue(ConfigurationOverrides);
        hash.AddValue(Tags);
        hash.AddValue(JobTemplateId);
        hash.AddValue(JobTemplateParameters);
        hash.AddValue(RetryPolicyConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
