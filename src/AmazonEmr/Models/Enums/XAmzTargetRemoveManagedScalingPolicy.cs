using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveManagedScalingPolicy>))]
public sealed class XAmzTargetRemoveManagedScalingPolicy : OpenStringEnum<XAmzTargetRemoveManagedScalingPolicy>
{
    private XAmzTargetRemoveManagedScalingPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveManagedScalingPolicy ElasticMapReduceRemoveManagedScalingPolicy = new(
        "ElasticMapReduce.RemoveManagedScalingPolicy");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceRemoveManagedScalingPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceRemoveManagedScalingPolicy => onElasticMapReduceRemoveManagedScalingPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceRemoveManagedScalingPolicy, Action<string> otherwise)
    {
        if (this == ElasticMapReduceRemoveManagedScalingPolicy) onElasticMapReduceRemoveManagedScalingPolicy();
        else otherwise(Value);
    }
}
