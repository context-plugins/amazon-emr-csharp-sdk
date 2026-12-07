using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrStepApi>))]
public sealed class XAmzTargetAmazonEmrStepApi : OpenStringEnum<XAmzTargetAmazonEmrStepApi>
{
    private XAmzTargetAmazonEmrStepApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrStepApi ElasticMapReduceCancelSteps = new("ElasticMapReduce.CancelSteps");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceCancelSteps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceCancelSteps => onElasticMapReduceCancelSteps(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceCancelSteps, Action<string> otherwise)
    {
        if (this == ElasticMapReduceCancelSteps) onElasticMapReduceCancelSteps();
        else otherwise(Value);
    }
}
