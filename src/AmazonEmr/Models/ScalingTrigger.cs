using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ScalingTrigger
{
    [JsonPropertyName("CloudWatchAlarmDefinition")]
    public required CloudWatchAlarmDefinition CloudWatchAlarmDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
