using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetStudioSessionMapping>))]
public sealed class XAmzTargetGetStudioSessionMapping : OpenStringEnum<XAmzTargetGetStudioSessionMapping>
{
    private XAmzTargetGetStudioSessionMapping(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetStudioSessionMapping ElasticMapReduceGetStudioSessionMapping = new(
        "ElasticMapReduce.GetStudioSessionMapping");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceGetStudioSessionMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceGetStudioSessionMapping => onElasticMapReduceGetStudioSessionMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceGetStudioSessionMapping, Action<string> otherwise)
    {
        if (this == ElasticMapReduceGetStudioSessionMapping) onElasticMapReduceGetStudioSessionMapping();
        else otherwise(Value);
    }
}
