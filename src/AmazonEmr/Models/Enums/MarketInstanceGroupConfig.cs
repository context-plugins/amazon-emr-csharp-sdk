using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Market type of the Amazon EC2 instances used to create a cluster node.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketInstanceGroupConfig>))]
public sealed class MarketInstanceGroupConfig : OpenStringEnum<MarketInstanceGroupConfig>
{
    private MarketInstanceGroupConfig(string value) : base(value)
    {
    }

    public static readonly MarketInstanceGroupConfig OnDemand = new("ON_DEMAND");

    public static readonly MarketInstanceGroupConfig Spot = new("SPOT");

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
