using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrManagedScalingPolicyApi>))]
public sealed class XAmzTargetAmazonEmrManagedScalingPolicyApi : OpenStringEnum<XAmzTargetAmazonEmrManagedScalingPolicyApi>
{
    private XAmzTargetAmazonEmrManagedScalingPolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrManagedScalingPolicyApi ElasticMapReduceGetManagedScalingPolicy = new(
        "ElasticMapReduce.GetManagedScalingPolicy");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceGetManagedScalingPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceGetManagedScalingPolicy => onElasticMapReduceGetManagedScalingPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceGetManagedScalingPolicy, Action<string> otherwise)
    {
        if (this == ElasticMapReduceGetManagedScalingPolicy) onElasticMapReduceGetManagedScalingPolicy();
        else otherwise(Value);
    }
}
