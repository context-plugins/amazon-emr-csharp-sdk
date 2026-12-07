using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record VirtualclustersEndpointsRequest
{
    /// <summary>
    /// The name of the managed endpoint.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of the managed endpoint.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon EMR release version.
    /// </summary>
    [JsonPropertyName("releaseLabel")]
    public required string ReleaseLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the execution role.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The certificate ARN provided by users for the managed endpoint. This field is under deprecation and will be removed in future releases.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateArn")]
    public string? CertificateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationOverrides")]
    public ConfigurationOverrides? ConfigurationOverrides { get; init; }

    /// <summary>
    /// The client idempotency token for this create call.
    /// </summary>
    [JsonPropertyName("clientToken")]
    public required string ClientToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags of the managed endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The number of idle minutes before the managed endpoint session times out.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionIdleTimeoutInMinutes")]
    public int? SessionIdleTimeoutInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VirtualclustersEndpointsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && CertificateArn.ValueEquals(other.CertificateArn)
            && ConfigurationOverrides.ValueEquals(other.ConfigurationOverrides)
            && ClientToken.ValueEquals(other.ClientToken)
            && Tags.ValueEquals(other.Tags)
            && SessionIdleTimeoutInMinutes.ValueEquals(other.SessionIdleTimeoutInMinutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(CertificateArn);
        hash.AddValue(ConfigurationOverrides);
        hash.AddValue(ClientToken);
        hash.AddValue(Tags);
        hash.AddValue(SessionIdleTimeoutInMinutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
