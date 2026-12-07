using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Role of the instance in the cluster. Starting with Amazon EMR release 5.23.0, the only supported instance role is MASTER.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceRolePlacementGroupConfig>))]
public sealed class InstanceRolePlacementGroupConfig : OpenStringEnum<InstanceRolePlacementGroupConfig>
{
    private InstanceRolePlacementGroupConfig(string value) : base(value)
    {
    }

    public static readonly InstanceRolePlacementGroupConfig Master = new("MASTER");

    public static readonly InstanceRolePlacementGroupConfig Core = new("CORE");

    public static readonly InstanceRolePlacementGroupConfig Task = new("TASK");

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
