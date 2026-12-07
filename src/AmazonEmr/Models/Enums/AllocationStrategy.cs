using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies one of the following strategies to launch Spot Instance fleets: capacity-optimized, price-capacity-optimized, lowest-price, or diversified, and capacity-optimized-prioritized. For more information on the provisioning strategies, see Allocation strategies for Spot Instances in the Amazon EC2 User Guide for Linux Instances. When you launch a Spot Instance fleet with the old console, it automatically launches with the capacity-optimized strategy. You can't change the allocation strategy from the old console.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationStrategy>))]
public sealed class AllocationStrategy : OpenStringEnum<AllocationStrategy>
{
    private AllocationStrategy(string value) : base(value)
    {
    }

    public static readonly AllocationStrategy CapacityOptimized = new("capacity-optimized");

    public static readonly AllocationStrategy PriceCapacityOptimized = new("price-capacity-optimized");

    public static readonly AllocationStrategy LowestPrice = new("lowest-price");

    public static readonly AllocationStrategy Diversified = new("diversified");

    public static readonly AllocationStrategy CapacityOptimizedPrioritized = new("capacity-optimized-prioritized");

    public TResult Match<TResult>(Func<TResult> onCapacityOptimized,
        Func<TResult> onPriceCapacityOptimized,
        Func<TResult> onLowestPrice,
        Func<TResult> onDiversified,
        Func<TResult> onCapacityOptimizedPrioritized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CapacityOptimized => onCapacityOptimized(),
            _ when this == PriceCapacityOptimized => onPriceCapacityOptimized(),
            _ when this == LowestPrice => onLowestPrice(),
            _ when this == Diversified => onDiversified(),
            _ when this == CapacityOptimizedPrioritized => onCapacityOptimizedPrioritized(),
            _ => otherwise(Value)
        };

    public void Match(Action onCapacityOptimized,
        Action onPriceCapacityOptimized,
        Action onLowestPrice,
        Action onDiversified,
        Action onCapacityOptimizedPrioritized,
        Action<string> otherwise)
    {
        if (this == CapacityOptimized) onCapacityOptimized();
        else if (this == PriceCapacityOptimized) onPriceCapacityOptimized();
        else if (this == LowestPrice) onLowestPrice();
        else if (this == Diversified) onDiversified();
        else if (this == CapacityOptimizedPrioritized) onCapacityOptimizedPrioritized();
        else otherwise(Value);
    }
}
