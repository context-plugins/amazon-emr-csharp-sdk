using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The unit type used for specifying a managed scaling policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitType>))]
public sealed class UnitType : OpenStringEnum<UnitType>
{
    private UnitType(string value) : base(value)
    {
    }

    public static readonly UnitType InstanceFleetUnits = new("InstanceFleetUnits");

    public static readonly UnitType Instances = new("Instances");

    public static readonly UnitType Vcpu = new("VCPU");

    public TResult Match<TResult>(Func<TResult> onInstanceFleetUnits,
        Func<TResult> onInstances,
        Func<TResult> onVcpu,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceFleetUnits => onInstanceFleetUnits(),
            _ when this == Instances => onInstances(),
            _ when this == Vcpu => onVcpu(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceFleetUnits, Action onInstances, Action onVcpu, Action<string> otherwise)
    {
        if (this == InstanceFleetUnits) onInstanceFleetUnits();
        else if (this == Instances) onInstances();
        else if (this == Vcpu) onVcpu();
        else otherwise(Value);
    }
}
