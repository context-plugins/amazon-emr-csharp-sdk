using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveAutoTerminationPolicy>))]
public sealed class XAmzTargetRemoveAutoTerminationPolicy : OpenStringEnum<XAmzTargetRemoveAutoTerminationPolicy>
{
    private XAmzTargetRemoveAutoTerminationPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveAutoTerminationPolicy ElasticMapReduceRemoveAutoTerminationPolicy = new(
        "ElasticMapReduce.RemoveAutoTerminationPolicy");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceRemoveAutoTerminationPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceRemoveAutoTerminationPolicy => onElasticMapReduceRemoveAutoTerminationPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceRemoveAutoTerminationPolicy, Action<string> otherwise)
    {
        if (this == ElasticMapReduceRemoveAutoTerminationPolicy) onElasticMapReduceRemoveAutoTerminationPolicy();
        else otherwise(Value);
    }
}
