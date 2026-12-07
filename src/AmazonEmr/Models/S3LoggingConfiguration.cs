using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record S3LoggingConfiguration
{
    /// <summary>
    /// A map that specifies the upload policy for each log type. The key is the log type, and the value is the upload policy. Valid log types: system-logs: EMR Daemon logs. application-logs: Framework logs from Hadoop, Spark, Hive and other applications running on the cluster. persistent-ui-logs: Logs required for persistent application UIs such as Spark History Server and Tez UI. Valid upload policies: emr-managed: Standard behavior. Logs are uploaded to S3 bucket as configured in your LogUri, with certain logs retained by the service for operational support and troubleshooting purposes. on-customer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogTypeUploadPolicy")]
    public IReadOnlyDictionary<string, LogTypeUploadPolicy>? LogTypeUploadPolicy
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3LoggingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LogTypeUploadPolicy.ValueEquals(other.LogTypeUploadPolicy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LogTypeUploadPolicy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
