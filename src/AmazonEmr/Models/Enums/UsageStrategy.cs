using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Indicates whether to use unused Capacity Reservations for fulfilling On-Demand capacity. If you specify use-capacity-reservations-first, the fleet uses unused Capacity Reservations to fulfill On-Demand capacity up to the target On-Demand capacity. If multiple instance pools have unused Capacity Reservations, the On-Demand allocation strategy (lowest-price) is applied. If the number of unused Capacity Reservations is less than the On-Demand target capacity, the remaining On-Demand target capacity is launched according to the On-Demand allocation strategy (lowest-price). If you do not specify a
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UsageStrategy>))]
public sealed class UsageStrategy : OpenStringEnum<UsageStrategy>
{
    private UsageStrategy(string value) : base(value)
    {
    }

    public static readonly UsageStrategy UseCapacityReservationsFirst = new("use-capacity-reservations-first");

    public TResult Match<TResult>(Func<TResult> onUseCapacityReservationsFirst, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UseCapacityReservationsFirst => onUseCapacityReservationsFirst(),
            _ => otherwise(Value)
        };

    public void Match(Action onUseCapacityReservationsFirst, Action<string> otherwise)
    {
        if (this == UseCapacityReservationsFirst) onUseCapacityReservationsFirst();
        else otherwise(Value);
    }
}
