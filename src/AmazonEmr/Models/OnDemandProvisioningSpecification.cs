using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record OnDemandProvisioningSpecification
{
    /// <summary>
    /// Specifies the strategy to use in launching On-Demand instance fleets. Available options are lowest-price and prioritized. lowest-price specifies to launch the instances with the lowest price first, and prioritized specifies that Amazon EMR should launch the instances with the highest priority first. The default is lowest-price.
    /// </summary>
    [JsonPropertyName("AllocationStrategy")]
    public required AllocationStrategyOnDemandProvisioningSpecification AllocationStrategy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationOptions")]
    public OnDemandCapacityReservationOptions? CapacityReservationOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
