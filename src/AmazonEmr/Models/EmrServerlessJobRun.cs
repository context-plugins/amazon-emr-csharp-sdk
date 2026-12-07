using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EmrServerlessJobRun
{
    /// <summary>
    /// The ID of the application the job is running on.
    /// </summary>
    [JsonPropertyName("applicationId")]
    public required string ApplicationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the job run.
    /// </summary>
    [JsonPropertyName("jobRunId")]
    public required string JobRunId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The optional job run name. This doesn't have to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The execution role ARN of the job run.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user who created the job run.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the job run was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The date and time when the job run was updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The execution role ARN of the job run.
    /// </summary>
    [JsonPropertyName("executionRole")]
    public required string ExecutionRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionIamPolicy")]
    public JobRunExecutionIamPolicy? ExecutionIamPolicy { get; init; }

    /// <summary>
    /// The state of the job run.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state details of the job run.
    /// </summary>
    [JsonPropertyName("stateDetails")]
    public required string StateDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon EMR release associated with the application your job is running on.
    /// </summary>
    [JsonPropertyName("releaseLabel")]
    public required string ReleaseLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationOverrides")]
    public EmrServerlessConfigurationOverrides? ConfigurationOverrides { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("jobDriver")]
    public required EmrServerlessJobDriver JobDriver
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalResourceUtilization")]
    public TotalResourceUtilization? TotalResourceUtilization { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The job run total execution duration in seconds. This field is only available for job runs in a COMPLETED, FAILED, or CANCELLED state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalExecutionDurationSeconds")]
    public int? TotalExecutionDurationSeconds { get; init; }

    /// <summary>
    /// Returns the job run timeout value from the StartJobRun call. If you didn't specify a timeout, this value defaults to 720 minutes. For BATCH mode job runs, the maximum value is 10080 minutes (7 days) starting with Amazon EMR release 7.11.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionTimeoutMinutes")]
    public int? ExecutionTimeoutMinutes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billedResourceUtilization")]
    public ResourceUtilization? BilledResourceUtilization { get; init; }

    /// <summary>
    /// The mode of the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public string? Mode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retryPolicy")]
    public RetryPolicyModel? RetryPolicy { get; init; }

    /// <summary>
    /// The attempt of the job run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attempt")]
    public int? Attempt { get; init; }

    /// <summary>
    /// The date and time of when the job run attempt was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attemptCreatedAt")]
    public DateTimeOffset? AttemptCreatedAt { get; init; }

    /// <summary>
    /// The date and time of when the job run attempt was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attemptUpdatedAt")]
    public DateTimeOffset? AttemptUpdatedAt { get; init; }

    /// <summary>
    /// The date and time when the job moved to the RUNNING state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The date and time when the job was terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endedAt")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// The total time for a job in the QUEUED state in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queuedDurationMilliseconds")]
    public int? QueuedDurationMilliseconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageConfiguration")]
    public ImageConfiguration? ImageConfiguration { get; init; }

    /// <summary>
    /// The specification applied to each worker type. Includes the JobRun-level ImageConfiguration when the applicationLevelDigestResolution is false for the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workerTypeSpecifications")]
    public IReadOnlyDictionary<string, WorkerTypeSpecification>? WorkerTypeSpecifications
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EmrServerlessJobRun? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationId.ValueEquals(other.ApplicationId)
            && JobRunId.ValueEquals(other.JobRunId)
            && Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && ExecutionRole.ValueEquals(other.ExecutionRole)
            && ExecutionIamPolicy.ValueEquals(other.ExecutionIamPolicy)
            && State.ValueEquals(other.State)
            && StateDetails.ValueEquals(other.StateDetails)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && ConfigurationOverrides.ValueEquals(other.ConfigurationOverrides)
            && JobDriver.ValueEquals(other.JobDriver)
            && Tags.ValueEquals(other.Tags)
            && TotalResourceUtilization.ValueEquals(other.TotalResourceUtilization)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && TotalExecutionDurationSeconds.ValueEquals(other.TotalExecutionDurationSeconds)
            && ExecutionTimeoutMinutes.ValueEquals(other.ExecutionTimeoutMinutes)
            && BilledResourceUtilization.ValueEquals(other.BilledResourceUtilization)
            && Mode.ValueEquals(other.Mode)
            && RetryPolicy.ValueEquals(other.RetryPolicy)
            && Attempt.ValueEquals(other.Attempt)
            && AttemptCreatedAt.ValueEquals(other.AttemptCreatedAt)
            && AttemptUpdatedAt.ValueEquals(other.AttemptUpdatedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && QueuedDurationMilliseconds.ValueEquals(other.QueuedDurationMilliseconds)
            && ImageConfiguration.ValueEquals(other.ImageConfiguration)
            && WorkerTypeSpecifications.ValueEquals(other.WorkerTypeSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationId);
        hash.AddValue(JobRunId);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(ExecutionRole);
        hash.AddValue(ExecutionIamPolicy);
        hash.AddValue(State);
        hash.AddValue(StateDetails);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(ConfigurationOverrides);
        hash.AddValue(JobDriver);
        hash.AddValue(Tags);
        hash.AddValue(TotalResourceUtilization);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(TotalExecutionDurationSeconds);
        hash.AddValue(ExecutionTimeoutMinutes);
        hash.AddValue(BilledResourceUtilization);
        hash.AddValue(Mode);
        hash.AddValue(RetryPolicy);
        hash.AddValue(Attempt);
        hash.AddValue(AttemptCreatedAt);
        hash.AddValue(AttemptUpdatedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(QueuedDurationMilliseconds);
        hash.AddValue(ImageConfiguration);
        hash.AddValue(WorkerTypeSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
