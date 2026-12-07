using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListInstanceFleets>))]
public sealed class XAmzTargetListInstanceFleets : OpenStringEnum<XAmzTargetListInstanceFleets>
{
    private XAmzTargetListInstanceFleets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListInstanceFleets ElasticMapReduceListInstanceFleets = new(
        "ElasticMapReduce.ListInstanceFleets");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListInstanceFleets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListInstanceFleets => onElasticMapReduceListInstanceFleets(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListInstanceFleets, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListInstanceFleets) onElasticMapReduceListInstanceFleets();
        else otherwise(Value);
    }
}
