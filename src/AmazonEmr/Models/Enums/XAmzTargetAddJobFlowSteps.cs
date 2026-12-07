using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddJobFlowSteps>))]
public sealed class XAmzTargetAddJobFlowSteps : OpenStringEnum<XAmzTargetAddJobFlowSteps>
{
    private XAmzTargetAddJobFlowSteps(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddJobFlowSteps ElasticMapReduceAddJobFlowSteps = new(
        "ElasticMapReduce.AddJobFlowSteps");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceAddJobFlowSteps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceAddJobFlowSteps => onElasticMapReduceAddJobFlowSteps(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceAddJobFlowSteps, Action<string> otherwise)
    {
        if (this == ElasticMapReduceAddJobFlowSteps) onElasticMapReduceAddJobFlowSteps();
        else otherwise(Value);
    }
}
