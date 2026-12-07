using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteStudioSessionMapping>))]
public sealed class XAmzTargetDeleteStudioSessionMapping : OpenStringEnum<XAmzTargetDeleteStudioSessionMapping>
{
    private XAmzTargetDeleteStudioSessionMapping(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteStudioSessionMapping ElasticMapReduceDeleteStudioSessionMapping = new(
        "ElasticMapReduce.DeleteStudioSessionMapping");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDeleteStudioSessionMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceDeleteStudioSessionMapping => onElasticMapReduceDeleteStudioSessionMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDeleteStudioSessionMapping, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDeleteStudioSessionMapping) onElasticMapReduceDeleteStudioSessionMapping();
        else otherwise(Value);
    }
}
