using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateStudio>))]
public sealed class XAmzTargetUpdateStudio : OpenStringEnum<XAmzTargetUpdateStudio>
{
    private XAmzTargetUpdateStudio(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateStudio ElasticMapReduceUpdateStudio = new("ElasticMapReduce.UpdateStudio");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceUpdateStudio, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceUpdateStudio => onElasticMapReduceUpdateStudio(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceUpdateStudio, Action<string> otherwise)
    {
        if (this == ElasticMapReduceUpdateStudio) onElasticMapReduceUpdateStudio();
        else otherwise(Value);
    }
}
