using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTerminateJobFlows>))]
public sealed class XAmzTargetTerminateJobFlows : OpenStringEnum<XAmzTargetTerminateJobFlows>
{
    private XAmzTargetTerminateJobFlows(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTerminateJobFlows ElasticMapReduceTerminateJobFlows = new(
        "ElasticMapReduce.TerminateJobFlows");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceTerminateJobFlows, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceTerminateJobFlows => onElasticMapReduceTerminateJobFlows(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceTerminateJobFlows, Action<string> otherwise)
    {
        if (this == ElasticMapReduceTerminateJobFlows) onElasticMapReduceTerminateJobFlows();
        else otherwise(Value);
    }
}
