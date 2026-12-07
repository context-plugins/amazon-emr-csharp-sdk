using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSteps>))]
public sealed class XAmzTargetListSteps : OpenStringEnum<XAmzTargetListSteps>
{
    private XAmzTargetListSteps(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSteps ElasticMapReduceListSteps = new("ElasticMapReduce.ListSteps");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListSteps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListSteps => onElasticMapReduceListSteps(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListSteps, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListSteps) onElasticMapReduceListSteps();
        else otherwise(Value);
    }
}
