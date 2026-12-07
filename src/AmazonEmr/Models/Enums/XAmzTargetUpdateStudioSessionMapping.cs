using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateStudioSessionMapping>))]
public sealed class XAmzTargetUpdateStudioSessionMapping : OpenStringEnum<XAmzTargetUpdateStudioSessionMapping>
{
    private XAmzTargetUpdateStudioSessionMapping(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateStudioSessionMapping ElasticMapReduceUpdateStudioSessionMapping = new(
        "ElasticMapReduce.UpdateStudioSessionMapping");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceUpdateStudioSessionMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceUpdateStudioSessionMapping => onElasticMapReduceUpdateStudioSessionMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceUpdateStudioSessionMapping, Action<string> otherwise)
    {
        if (this == ElasticMapReduceUpdateStudioSessionMapping) onElasticMapReduceUpdateStudioSessionMapping();
        else otherwise(Value);
    }
}
