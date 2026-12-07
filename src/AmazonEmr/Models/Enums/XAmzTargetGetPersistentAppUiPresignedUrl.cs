using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPersistentAppUiPresignedUrl>))]
public sealed class XAmzTargetGetPersistentAppUiPresignedUrl : OpenStringEnum<XAmzTargetGetPersistentAppUiPresignedUrl>
{
    private XAmzTargetGetPersistentAppUiPresignedUrl(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPersistentAppUiPresignedUrl ElasticMapReduceGetPersistentAppUiPresignedUrl = new(
        "ElasticMapReduce.GetPersistentAppUIPresignedURL");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceGetPersistentAppUiPresignedUrl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceGetPersistentAppUiPresignedUrl => onElasticMapReduceGetPersistentAppUiPresignedUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceGetPersistentAppUiPresignedUrl, Action<string> otherwise)
    {
        if (this == ElasticMapReduceGetPersistentAppUiPresignedUrl) onElasticMapReduceGetPersistentAppUiPresignedUrl();
        else otherwise(Value);
    }
}
