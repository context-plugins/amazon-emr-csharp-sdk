using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record InstanceGroupDetail
{
    /// <summary>
    /// Unique identifier for the instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroupId")]
    public string? InstanceGroupId { get; init; }

    /// <summary>
    /// Friendly name for the instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Market type of the Amazon EC2 instances used to create a cluster node.
    /// </summary>
    [JsonPropertyName("Market")]
    public required MarketVariantOlrmza Market
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Instance group role in the cluster
    /// </summary>
    [JsonPropertyName("InstanceRole")]
    public required InstanceRoleAmazonEmrOperationsApi InstanceRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The bid price for each Amazon EC2 Spot Instance type as defined by InstanceType. Expressed in USD. If neither BidPrice nor BidPriceAsPercentageOfOnDemandPrice is provided, BidPriceAsPercentageOfOnDemandPrice defaults to 100%.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BidPrice")]
    public string? BidPrice { get; init; }

    /// <summary>
    /// Amazon EC2 instance type.
    /// </summary>
    [JsonPropertyName("InstanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Target number of instances to run in the instance group.
    /// </summary>
    [JsonPropertyName("InstanceRequestCount")]
    public required int InstanceRequestCount { get; init; }

    /// <summary>
    /// Actual count of running instances.
    /// </summary>
    [JsonPropertyName("InstanceRunningCount")]
    public required int InstanceRunningCount { get; init; }

    /// <summary>
    /// State of instance group. The following values are no longer supported: STARTING, TERMINATED, and FAILED.
    /// </summary>
    [JsonPropertyName("State")]
    public required StateInstanceGroupDetail State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Details regarding the state of the instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastStateChangeReason")]
    public string? LastStateChangeReason { get; init; }

    /// <summary>
    /// The date/time the instance group was created.
    /// </summary>
    [JsonPropertyName("CreationDateTime")]
    public required DateTimeOffset CreationDateTime { get; init; }

    /// <summary>
    /// The date/time the instance group was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public DateTimeOffset? StartDateTime { get; init; }

    /// <summary>
    /// The date/time the instance group was available to the cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadyDateTime")]
    public DateTimeOffset? ReadyDateTime { get; init; }

    /// <summary>
    /// The date/time the instance group was terminated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDateTime")]
    public DateTimeOffset? EndDateTime { get; init; }

    /// <summary>
    /// The custom AMI ID to use for the provisioned instance group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomAmiId")]
    public string? CustomAmiId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
