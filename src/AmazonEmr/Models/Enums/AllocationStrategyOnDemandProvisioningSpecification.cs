using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies the strategy to use in launching On-Demand instance fleets. Available options are lowest-price and prioritized. lowest-price specifies to launch the instances with the lowest price first, and prioritized specifies that Amazon EMR should launch the instances with the highest priority first. The default is lowest-price.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationStrategyOnDemandProvisioningSpecification>))]
public sealed class AllocationStrategyOnDemandProvisioningSpecification : OpenStringEnum<AllocationStrategyOnDemandProvisioningSpecification>
{
    private AllocationStrategyOnDemandProvisioningSpecification(string value) : base(value)
    {
    }

    public static readonly AllocationStrategyOnDemandProvisioningSpecification LowestPrice = new("lowest-price");

    public static readonly AllocationStrategyOnDemandProvisioningSpecification Prioritized = new("prioritized");

    public TResult Match<TResult>(Func<TResult> onLowestPrice,
        Func<TResult> onPrioritized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LowestPrice => onLowestPrice(),
            _ when this == Prioritized => onPrioritized(),
            _ => otherwise(Value)
        };

    public void Match(Action onLowestPrice, Action onPrioritized, Action<string> otherwise)
    {
        if (this == LowestPrice) onLowestPrice();
        else if (this == Prioritized) onPrioritized();
        else otherwise(Value);
    }
}
