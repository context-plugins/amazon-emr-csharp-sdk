using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutManagedScalingPolicy>))]
public sealed class XAmzTargetPutManagedScalingPolicy : OpenStringEnum<XAmzTargetPutManagedScalingPolicy>
{
    private XAmzTargetPutManagedScalingPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutManagedScalingPolicy ElasticMapReducePutManagedScalingPolicy = new(
        "ElasticMapReduce.PutManagedScalingPolicy");

    public TResult Match<TResult>(Func<TResult> onElasticMapReducePutManagedScalingPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReducePutManagedScalingPolicy => onElasticMapReducePutManagedScalingPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReducePutManagedScalingPolicy, Action<string> otherwise)
    {
        if (this == ElasticMapReducePutManagedScalingPolicy) onElasticMapReducePutManagedScalingPolicy();
        else otherwise(Value);
    }
}
