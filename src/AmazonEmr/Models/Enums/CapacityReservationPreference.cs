using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Indicates the instance's Capacity Reservation preferences. Possible preferences include: open - The instance can run in any open Capacity Reservation that has matching attributes (instance type, platform, Availability Zone). none - The instance avoids running in a Capacity Reservation even if one is available. The instance runs as an On-Demand Instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityReservationPreference>))]
public sealed class CapacityReservationPreference : OpenStringEnum<CapacityReservationPreference>
{
    private CapacityReservationPreference(string value) : base(value)
    {
    }

    public static readonly CapacityReservationPreference Open = new("open");

    public static readonly CapacityReservationPreference None = new("none");

    public TResult Match<TResult>(Func<TResult> onOpen, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onNone, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
