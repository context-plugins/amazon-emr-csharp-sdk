using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record VirtualCluster
{
    /// <summary>
    /// The ID of the virtual cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the virtual cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The ARN of the virtual cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The state of the virtual cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateAmazonEmrVirtualClustersApi? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerProvider")]
    public ContainerProvider? ContainerProvider { get; init; }

    /// <summary>
    /// The date and time when the virtual cluster is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The assigned tags of the virtual cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The ID of the security configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityConfigurationId")]
    public string? SecurityConfigurationId { get; init; }

    /// <summary>
    /// Specifies whether the virtual cluster has session support enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionEnabled")]
    public bool? SessionEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulerConfiguration")]
    public SchedulerConfiguration? SchedulerConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulerStatus")]
    public SchedulerStatus? SchedulerStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VirtualCluster? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && State.ValueEquals(other.State)
            && ContainerProvider.ValueEquals(other.ContainerProvider)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Tags.ValueEquals(other.Tags)
            && SecurityConfigurationId.ValueEquals(other.SecurityConfigurationId)
            && SessionEnabled.ValueEquals(other.SessionEnabled)
            && SchedulerConfiguration.ValueEquals(other.SchedulerConfiguration)
            && SchedulerStatus.ValueEquals(other.SchedulerStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(State);
        hash.AddValue(ContainerProvider);
        hash.AddValue(CreatedAt);
        hash.AddValue(Tags);
        hash.AddValue(SecurityConfigurationId);
        hash.AddValue(SessionEnabled);
        hash.AddValue(SchedulerConfiguration);
        hash.AddValue(SchedulerStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
