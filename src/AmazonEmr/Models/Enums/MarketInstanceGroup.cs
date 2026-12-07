using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The marketplace to provision instances for this group. Valid values are ON_DEMAND or SPOT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketInstanceGroup>))]
public sealed class MarketInstanceGroup : OpenStringEnum<MarketInstanceGroup>
{
    private MarketInstanceGroup(string value) : base(value)
    {
    }

    public static readonly MarketInstanceGroup OnDemand = new("ON_DEMAND");

    public static readonly MarketInstanceGroup Spot = new("SPOT");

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
