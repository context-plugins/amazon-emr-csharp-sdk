using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrStudioApi>))]
public sealed class XAmzTargetAmazonEmrStudioApi : OpenStringEnum<XAmzTargetAmazonEmrStudioApi>
{
    private XAmzTargetAmazonEmrStudioApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrStudioApi ElasticMapReduceCreateStudio = new(
        "ElasticMapReduce.CreateStudio");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceCreateStudio, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceCreateStudio => onElasticMapReduceCreateStudio(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceCreateStudio, Action<string> otherwise)
    {
        if (this == ElasticMapReduceCreateStudio) onElasticMapReduceCreateStudio();
        else otherwise(Value);
    }
}
