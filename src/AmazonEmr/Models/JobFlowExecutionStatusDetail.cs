using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record JobFlowExecutionStatusDetail
{
    /// <summary>
    /// The state of the job flow.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateJobFlowExecutionStatusDetail State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The creation date and time of the job flow.
    /// </summary>
    [JsonPropertyName("CreationDateTime")]
    public required DateTimeOffset CreationDateTime { get; init; }

    /// <summary>
    /// The start date and time of the job flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The date and time when the job flow was ready to start running bootstrap actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadyDateTime")]
    public DateTimeOffset? ReadyDateTime { get; init; }

    /// <summary>
    /// The completion date and time of the job flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// Description of the job flow last changed state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastStateChangeReason")]
    public string? LastStateChangeReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
