using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record Session
{
    /// <summary>
    /// The ID of the session.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the cluster that the session belongs to.
    /// </summary>
    [JsonPropertyName("ClusterId")]
    public required string ClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the session, if one was provided at creation time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the session.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current state of the session. Valid values are SUBMITTED, STARTING, STARTED, IDLE, BUSY, TERMINATING, TERMINATED, and FAILED.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateAmazonEmrSessionApi State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A human-readable message describing the most recent state change.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateChangeReason")]
    public string? StateChangeReason { get; init; }

    /// <summary>
    /// The Amazon EMR release label of the cluster that the session is running on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReleaseLabel")]
    public string? ReleaseLabel { get; init; }

    /// <summary>
    /// The execution role ARN for the session. Amazon EMR uses this role to access Amazon Web Services resources on your behalf during session execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExecutionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID that owns the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The date and time that the session was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The date and time that the session was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The date and time that the session entered the STARTED state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// The date and time that the session was terminated or failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndedAt")]
    public DateTimeOffset? EndedAt { get; init; }

    /// <summary>
    /// The date and time that the session last entered the IDLE state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdleSince")]
    public DateTimeOffset? IdleSince { get; init; }

    /// <summary>
    /// The configuration overrides for the session. Only runtime configuration overrides are supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineConfigurations")]
    public IReadOnlyList<ConfigurationModel>? EngineConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoringConfiguration")]
    public SessionMonitoringConfiguration? MonitoringConfiguration { get; init; }

    /// <summary>
    /// The idle timeout, in minutes. If the session is idle for this duration, Amazon EMR automatically terminates it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionIdleTimeoutInMinutes")]
    public int? SessionIdleTimeoutInMinutes { get; init; }

    /// <summary>
    /// The Spark Connect server URL for the session. Use this URL with the Credentials returned by GetSessionEndpoint to connect directly to the session over VPC peering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerUrl")]
    public string? ServerUrl { get; init; }

    /// <summary>
    /// The tags associated with the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Session? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ClusterId.ValueEquals(other.ClusterId)
            && Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && State.ValueEquals(other.State)
            && StateChangeReason.ValueEquals(other.StateChangeReason)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && AccountId.ValueEquals(other.AccountId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && StartedAt.ValueEquals(other.StartedAt)
            && EndedAt.ValueEquals(other.EndedAt)
            && IdleSince.ValueEquals(other.IdleSince)
            && EngineConfigurations.ValueEquals(other.EngineConfigurations)
            && MonitoringConfiguration.ValueEquals(other.MonitoringConfiguration)
            && SessionIdleTimeoutInMinutes.ValueEquals(other.SessionIdleTimeoutInMinutes)
            && ServerUrl.ValueEquals(other.ServerUrl)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ClusterId);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(State);
        hash.AddValue(StateChangeReason);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(AccountId);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(StartedAt);
        hash.AddValue(EndedAt);
        hash.AddValue(IdleSince);
        hash.AddValue(EngineConfigurations);
        hash.AddValue(MonitoringConfiguration);
        hash.AddValue(SessionIdleTimeoutInMinutes);
        hash.AddValue(ServerUrl);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
