using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetKeepJobFlowAliveWhenNoSteps>))]
public sealed class XAmzTargetSetKeepJobFlowAliveWhenNoSteps : OpenStringEnum<XAmzTargetSetKeepJobFlowAliveWhenNoSteps>
{
    private XAmzTargetSetKeepJobFlowAliveWhenNoSteps(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetKeepJobFlowAliveWhenNoSteps ElasticMapReduceSetKeepJobFlowAliveWhenNoSteps = new(
        "ElasticMapReduce.SetKeepJobFlowAliveWhenNoSteps");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceSetKeepJobFlowAliveWhenNoSteps,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceSetKeepJobFlowAliveWhenNoSteps => onElasticMapReduceSetKeepJobFlowAliveWhenNoSteps(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceSetKeepJobFlowAliveWhenNoSteps, Action<string> otherwise)
    {
        if (this == ElasticMapReduceSetKeepJobFlowAliveWhenNoSteps) onElasticMapReduceSetKeepJobFlowAliveWhenNoSteps();
        else otherwise(Value);
    }
}
