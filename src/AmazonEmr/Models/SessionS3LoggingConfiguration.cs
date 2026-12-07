using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SessionS3LoggingConfiguration
{
    /// <summary>
    /// Whether Amazon S3 logging is enabled for the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The Amazon S3 destination URI where session logs are published.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogUri")]
    public string? LogUri { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key used to encrypt logs published to Amazon S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    /// <summary>
    /// A map of log component names (for example, SPARK_DRIVER, SPARK_EXECUTOR) to the list of log types to publish for that component (for example, stdout, stderr).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogTypes")]
    public IReadOnlyDictionary<string, JsonElement>? LogTypes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SessionS3LoggingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Enabled.ValueEquals(other.Enabled)
            && LogUri.ValueEquals(other.LogUri)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && LogTypes.ValueEquals(other.LogTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Enabled);
        hash.AddValue(LogUri);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(LogTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
