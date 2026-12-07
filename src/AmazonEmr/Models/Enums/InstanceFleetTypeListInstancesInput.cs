using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The node type of the instance fleet. For example MASTER, CORE, or TASK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceFleetTypeListInstancesInput>))]
public sealed class InstanceFleetTypeListInstancesInput : OpenStringEnum<InstanceFleetTypeListInstancesInput>
{
    private InstanceFleetTypeListInstancesInput(string value) : base(value)
    {
    }

    public static readonly InstanceFleetTypeListInstancesInput Master = new("MASTER");

    public static readonly InstanceFleetTypeListInstancesInput Core = new("CORE");

    public static readonly InstanceFleetTypeListInstancesInput Task = new("TASK");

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
