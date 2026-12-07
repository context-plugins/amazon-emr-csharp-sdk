using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Specifies the allocation strategy to use to launch Spot instances during a resize. If you run Amazon EMR releases 6.9.0 or higher, the default is price-capacity-optimized. If you run Amazon EMR releases 6.8.0 or lower, the default is capacity-optimized.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationStrategySpotResizingSpecification>))]
public sealed class AllocationStrategySpotResizingSpecification : OpenStringEnum<AllocationStrategySpotResizingSpecification>
{
    private AllocationStrategySpotResizingSpecification(string value) : base(value)
    {
    }

    public static readonly AllocationStrategySpotResizingSpecification CapacityOptimized = new("capacity-optimized");

    public static readonly AllocationStrategySpotResizingSpecification PriceCapacityOptimized = new(
        "price-capacity-optimized");

    public static readonly AllocationStrategySpotResizingSpecification LowestPrice = new("lowest-price");

    public static readonly AllocationStrategySpotResizingSpecification Diversified = new("diversified");

    public static readonly AllocationStrategySpotResizingSpecification CapacityOptimizedPrioritized = new(
        "capacity-optimized-prioritized");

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
