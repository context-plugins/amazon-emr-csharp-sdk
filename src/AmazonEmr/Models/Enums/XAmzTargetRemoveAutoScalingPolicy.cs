using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveAutoScalingPolicy>))]
public sealed class XAmzTargetRemoveAutoScalingPolicy : OpenStringEnum<XAmzTargetRemoveAutoScalingPolicy>
{
    private XAmzTargetRemoveAutoScalingPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveAutoScalingPolicy ElasticMapReduceRemoveAutoScalingPolicy = new(
        "ElasticMapReduce.RemoveAutoScalingPolicy");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceRemoveAutoScalingPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceRemoveAutoScalingPolicy => onElasticMapReduceRemoveAutoScalingPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceRemoveAutoScalingPolicy, Action<string> otherwise)
    {
        if (this == ElasticMapReduceRemoveAutoScalingPolicy) onElasticMapReduceRemoveAutoScalingPolicy();
        else otherwise(Value);
    }
}
