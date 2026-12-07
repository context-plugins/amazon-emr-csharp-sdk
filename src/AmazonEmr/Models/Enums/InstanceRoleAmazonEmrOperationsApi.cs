using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Instance group role in the cluster
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceRoleAmazonEmrOperationsApi>))]
public sealed class InstanceRoleAmazonEmrOperationsApi : OpenStringEnum<InstanceRoleAmazonEmrOperationsApi>
{
    private InstanceRoleAmazonEmrOperationsApi(string value) : base(value)
    {
    }

    public static readonly InstanceRoleAmazonEmrOperationsApi Master = new("MASTER");

    public static readonly InstanceRoleAmazonEmrOperationsApi Core = new("CORE");

    public static readonly InstanceRoleAmazonEmrOperationsApi Task = new("TASK");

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
