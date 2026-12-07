using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ApplicationsSessionsRequest
{
    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If you retry a request that completed successfully using the same client token, the server returns the successful response without performing the operation again.
    /// </summary>
    [JsonPropertyName("clientToken")]
    public required string ClientToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The execution role ARN for the session. Amazon EMR Serverless uses this role to access Amazon Web Services resources on your behalf during session execution.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationOverrides")]
    public SessionConfigurationOverrides? ConfigurationOverrides { get; init; }

    /// <summary>
    /// The tags to assign to the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The idle timeout in minutes for the session. After the session remains idle for this duration, Amazon EMR Serverless automatically terminates it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idleTimeoutMinutes")]
    public int? IdleTimeoutMinutes { get; init; }

    /// <summary>
    /// The optional name for the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationsSessionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && ConfigurationOverrides.ValueEquals(other.ConfigurationOverrides)
            && Tags.ValueEquals(other.Tags)
            && IdleTimeoutMinutes.ValueEquals(other.IdleTimeoutMinutes)
            && Name.ValueEquals(other.Name)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(ConfigurationOverrides);
        hash.AddValue(Tags);
        hash.AddValue(IdleTimeoutMinutes);
        hash.AddValue(Name);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
