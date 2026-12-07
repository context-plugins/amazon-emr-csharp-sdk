using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListStudioSessionMappings>))]
public sealed class XAmzTargetListStudioSessionMappings : OpenStringEnum<XAmzTargetListStudioSessionMappings>
{
    private XAmzTargetListStudioSessionMappings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListStudioSessionMappings ElasticMapReduceListStudioSessionMappings = new(
        "ElasticMapReduce.ListStudioSessionMappings");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListStudioSessionMappings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListStudioSessionMappings => onElasticMapReduceListStudioSessionMappings(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListStudioSessionMappings, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListStudioSessionMappings) onElasticMapReduceListStudioSessionMappings();
        else otherwise(Value);
    }
}
