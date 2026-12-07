using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The node type that the instance fleet hosts. Valid values are MASTER, CORE, and TASK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceFleetType>))]
public sealed class InstanceFleetType : OpenStringEnum<InstanceFleetType>
{
    private InstanceFleetType(string value) : base(value)
    {
    }

    public static readonly InstanceFleetType Master = new("MASTER");

    public static readonly InstanceFleetType Core = new("CORE");

    public static readonly InstanceFleetType Task = new("TASK");

    public TResult Match<TResult>(Func<TResult> onMaster,
        Func<TResult> onCore,
        Func<TResult> onTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Master => onMaster(),
            _ when this == Core => onCore(),
            _ when this == Task => onTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onMaster, Action onCore, Action onTask, Action<string> otherwise)
    {
        if (this == Master) onMaster();
        else if (this == Core) onCore();
        else if (this == Task) onTask();
        else otherwise(Value);
    }
}
