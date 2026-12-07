using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAutoScalingPolicy>))]
public sealed class XAmzTargetPutAutoScalingPolicy : OpenStringEnum<XAmzTargetPutAutoScalingPolicy>
{
    private XAmzTargetPutAutoScalingPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAutoScalingPolicy ElasticMapReducePutAutoScalingPolicy = new(
        "ElasticMapReduce.PutAutoScalingPolicy");

    public TResult Match<TResult>(Func<TResult> onElasticMapReducePutAutoScalingPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReducePutAutoScalingPolicy => onElasticMapReducePutAutoScalingPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReducePutAutoScalingPolicy, Action<string> otherwise)
    {
        if (this == ElasticMapReducePutAutoScalingPolicy) onElasticMapReducePutAutoScalingPolicy();
        else otherwise(Value);
    }
}
