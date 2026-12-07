using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Not available for instance groups. Instance groups use the market type specified for the group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketScalingAction>))]
public sealed class MarketScalingAction : OpenStringEnum<MarketScalingAction>
{
    private MarketScalingAction(string value) : base(value)
    {
    }

    public static readonly MarketScalingAction OnDemand = new("ON_DEMAND");

    public static readonly MarketScalingAction Spot = new("SPOT");

    public TResult Match<TResult>(Func<TResult> onOnDemand, Func<TResult> onSpot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ when this == Spot => onSpot(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action onSpot, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else if (this == Spot) onSpot();
        else otherwise(Value);
    }
}
