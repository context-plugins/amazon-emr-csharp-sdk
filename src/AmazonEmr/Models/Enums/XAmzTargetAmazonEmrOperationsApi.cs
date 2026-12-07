using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrOperationsApi>))]
public sealed class XAmzTargetAmazonEmrOperationsApi : OpenStringEnum<XAmzTargetAmazonEmrOperationsApi>
{
    private XAmzTargetAmazonEmrOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrOperationsApi ElasticMapReduceGetOnClusterAppUiPresignedUrl = new(
        "ElasticMapReduce.GetOnClusterAppUIPresignedURL");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceGetOnClusterAppUiPresignedUrl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceGetOnClusterAppUiPresignedUrl => onElasticMapReduceGetOnClusterAppUiPresignedUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceGetOnClusterAppUiPresignedUrl, Action<string> otherwise)
    {
        if (this == ElasticMapReduceGetOnClusterAppUiPresignedUrl) onElasticMapReduceGetOnClusterAppUiPresignedUrl();
        else otherwise(Value);
    }
}
