using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRunJobFlow>))]
public sealed class XAmzTargetRunJobFlow : OpenStringEnum<XAmzTargetRunJobFlow>
{
    private XAmzTargetRunJobFlow(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRunJobFlow ElasticMapReduceRunJobFlow = new("ElasticMapReduce.RunJobFlow");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceRunJobFlow, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceRunJobFlow => onElasticMapReduceRunJobFlow(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceRunJobFlow, Action<string> otherwise)
    {
        if (this == ElasticMapReduceRunJobFlow) onElasticMapReduceRunJobFlow();
        else otherwise(Value);
    }
}
