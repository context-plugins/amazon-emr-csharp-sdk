using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies the allocation strategy to use to launch On-Demand instances during a resize. The default is lowest-price.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationStrategyOnDemandResizingSpecification>))]
public sealed class AllocationStrategyOnDemandResizingSpecification : OpenStringEnum<AllocationStrategyOnDemandResizingSpecification>
{
    private AllocationStrategyOnDemandResizingSpecification(string value) : base(value)
    {
    }

    public static readonly AllocationStrategyOnDemandResizingSpecification LowestPrice = new("lowest-price");

    public static readonly AllocationStrategyOnDemandResizingSpecification Prioritized = new("prioritized");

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
