using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListInstances>))]
public sealed class XAmzTargetListInstances : OpenStringEnum<XAmzTargetListInstances>
{
    private XAmzTargetListInstances(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListInstances ElasticMapReduceListInstances = new(
        "ElasticMapReduce.ListInstances");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListInstances, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListInstances => onElasticMapReduceListInstances(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListInstances, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListInstances) onElasticMapReduceListInstances();
        else otherwise(Value);
    }
}
