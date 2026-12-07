using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record JobRun
{
    /// <summary>
    /// The ID of the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The ID of the job run's virtual cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("virtualClusterId")]
    public string? VirtualClusterId { get; init; }

    /// <summary>
    /// The ARN of job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The state of the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateAmazonEmrJobrunsApi? State { get; init; }

    /// <summary>
    /// The client token used to start a job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The execution role ARN of the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The release version of Amazon EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("releaseLabel")]
    public string? ReleaseLabel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationOverrides")]
    public ConfigurationOverrides? ConfigurationOverrides { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobDriver")]
    public JobDriver? JobDriver { get; init; }

    /// <summary>
    /// The date and time when the job run was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The user who created the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// The date and time when the job run has finished.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finishedAt")]
    public DateTimeOffset? FinishedAt { get; init; }

    /// <summary>
    /// Additional details of the job run state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateDetails")]
    public string? StateDetails { get; init; }

    /// <summary>
    /// The reasons why the job run has failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public FailureReasonAmazonEmrJobrunsApi? FailureReason { get; init; }

    /// <summary>
    /// The assigned tags of the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retryPolicyConfiguration")]
    public RetryPolicyConfiguration? RetryPolicyConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retryPolicyExecution")]
    public RetryPolicyExecution? RetryPolicyExecution { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobRun? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && VirtualClusterId.ValueEquals(other.VirtualClusterId)
            && Arn.ValueEquals(other.Arn)
            && State.ValueEquals(other.State)
            && ClientToken.ValueEquals(other.ClientToken)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && ConfigurationOverrides.ValueEquals(other.ConfigurationOverrides)
            && JobDriver.ValueEquals(other.JobDriver)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && FinishedAt.ValueEquals(other.FinishedAt)
            && StateDetails.ValueEquals(other.StateDetails)
            && FailureReason.ValueEquals(other.FailureReason)
            && Tags.ValueEquals(other.Tags)
            && RetryPolicyConfiguration.ValueEquals(other.RetryPolicyConfiguration)
            && RetryPolicyExecution.ValueEquals(other.RetryPolicyExecution)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(VirtualClusterId);
        hash.AddValue(Arn);
        hash.AddValue(State);
        hash.AddValue(ClientToken);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(ConfigurationOverrides);
        hash.AddValue(JobDriver);
        hash.AddValue(CreatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(FinishedAt);
        hash.AddValue(StateDetails);
        hash.AddValue(FailureReason);
        hash.AddValue(Tags);
        hash.AddValue(RetryPolicyConfiguration);
        hash.AddValue(RetryPolicyExecution);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
