using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The type of the instance group. Valid values are MASTER, CORE or TASK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceGroupType>))]
public sealed class InstanceGroupType : OpenStringEnum<InstanceGroupType>
{
    private InstanceGroupType(string value) : base(value)
    {
    }

    public static readonly InstanceGroupType Master = new("MASTER");

    public static readonly InstanceGroupType Core = new("CORE");

    public static readonly InstanceGroupType Task = new("TASK");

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
