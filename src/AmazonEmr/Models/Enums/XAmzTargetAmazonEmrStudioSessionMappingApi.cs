using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrStudioSessionMappingApi>))]
public sealed class XAmzTargetAmazonEmrStudioSessionMappingApi : OpenStringEnum<XAmzTargetAmazonEmrStudioSessionMappingApi>
{
    private XAmzTargetAmazonEmrStudioSessionMappingApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrStudioSessionMappingApi ElasticMapReduceCreateStudioSessionMapping = new(
        "ElasticMapReduce.CreateStudioSessionMapping");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceCreateStudioSessionMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceCreateStudioSessionMapping => onElasticMapReduceCreateStudioSessionMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceCreateStudioSessionMapping, Action<string> otherwise)
    {
        if (this == ElasticMapReduceCreateStudioSessionMapping) onElasticMapReduceCreateStudioSessionMapping();
        else otherwise(Value);
    }
}
