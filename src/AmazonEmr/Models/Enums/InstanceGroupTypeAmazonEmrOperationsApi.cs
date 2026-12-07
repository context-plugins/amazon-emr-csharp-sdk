using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InstanceGroupTypeAmazonEmrOperationsApi>))]
public sealed class InstanceGroupTypeAmazonEmrOperationsApi : OpenStringEnum<InstanceGroupTypeAmazonEmrOperationsApi>
{
    private InstanceGroupTypeAmazonEmrOperationsApi(string value) : base(value)
    {
    }

    public static readonly InstanceGroupTypeAmazonEmrOperationsApi Master = new("MASTER");

    public static readonly InstanceGroupTypeAmazonEmrOperationsApi Core = new("CORE");

    public static readonly InstanceGroupTypeAmazonEmrOperationsApi Task = new("TASK");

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
