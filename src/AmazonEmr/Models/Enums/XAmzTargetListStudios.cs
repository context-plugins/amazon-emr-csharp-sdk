using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListStudios>))]
public sealed class XAmzTargetListStudios : OpenStringEnum<XAmzTargetListStudios>
{
    private XAmzTargetListStudios(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListStudios ElasticMapReduceListStudios = new("ElasticMapReduce.ListStudios");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListStudios, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListStudios => onElasticMapReduceListStudios(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListStudios, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListStudios) onElasticMapReduceListStudios();
        else otherwise(Value);
    }
}
