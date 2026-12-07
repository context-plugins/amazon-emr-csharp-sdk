using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EmrServerlessSession
{
    /// <summary>
    /// The ID of the application that the session belongs to.
    /// </summary>
    [JsonPropertyName("applicationId")]
    public required string ApplicationId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the session.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the session.
    /// </summary>
    [JsonPropertyName("arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The optional name of the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The state of the session.
    /// </summary>
    [JsonPropertyName("state")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional details about the current state of the session.
    /// </summary>
    [JsonPropertyName("stateDetails")]
    public required string StateDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon EMR release label associated with the session.
    /// </summary>
    [JsonPropertyName("releaseLabel")]
    public required string ReleaseLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the execution role for the session.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM principal that created the session.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public required string CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time that the session was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The date and time that the session was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// The date and time that the session moved to a running state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The date and time that the session was terminated or failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endedAt")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// The date and time that the session became idle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idleSince")]
    public DateTimeOffset? IdleSince { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationOverrides")]
    public SessionConfigurationOverrides? ConfigurationOverrides { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkConfiguration")]
    public NetworkConfiguration? NetworkConfiguration { get; init; }

    /// <summary>
    /// The idle timeout in minutes for the session. After the session remains idle for this duration, it is automatically terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idleTimeoutMinutes")]
    public int? IdleTimeoutMinutes { get; init; }

    /// <summary>
    /// The tags assigned to the session.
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
    [JsonPropertyName("billedResourceUtilization")]
    public ResourceUtilization? BilledResourceUtilization { get; init; }

    /// <summary>
    /// The total execution duration of the session in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalExecutionDurationSeconds")]
    public int? TotalExecutionDurationSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EmrServerlessSession? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ApplicationId.ValueEquals(other.ApplicationId)
            && SessionId.ValueEquals(other.SessionId)
            && Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && State.ValueEquals(other.State)
            && StateDetails.ValueEquals(other.StateDetails)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && IdleSince.ValueEquals(other.IdleSince)
            && ConfigurationOverrides.ValueEquals(other.ConfigurationOverrides)
            && NetworkConfiguration.ValueEquals(other.NetworkConfiguration)
            && IdleTimeoutMinutes.ValueEquals(other.IdleTimeoutMinutes)
            && Tags.ValueEquals(other.Tags)
            && TotalResourceUtilization.ValueEquals(other.TotalResourceUtilization)
            && BilledResourceUtilization.ValueEquals(other.BilledResourceUtilization)
            && TotalExecutionDurationSeconds.ValueEquals(other.TotalExecutionDurationSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ApplicationId);
        hash.AddValue(SessionId);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(State);
        hash.AddValue(StateDetails);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(CreatedBy);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(IdleSince);
        hash.AddValue(ConfigurationOverrides);
        hash.AddValue(NetworkConfiguration);
        hash.AddValue(IdleTimeoutMinutes);
        hash.AddValue(Tags);
        hash.AddValue(TotalResourceUtilization);
        hash.AddValue(BilledResourceUtilization);
        hash.AddValue(TotalExecutionDurationSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
