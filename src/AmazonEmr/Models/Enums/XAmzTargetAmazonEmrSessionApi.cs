using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrSessionApi>))]
public sealed class XAmzTargetAmazonEmrSessionApi : OpenStringEnum<XAmzTargetAmazonEmrSessionApi>
{
    private XAmzTargetAmazonEmrSessionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrSessionApi ElasticMapReduceGetSession = new(
        "ElasticMapReduce.GetSession");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceGetSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceGetSession => onElasticMapReduceGetSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceGetSession, Action<string> otherwise)
    {
        if (this == ElasticMapReduceGetSession) onElasticMapReduceGetSession();
        else otherwise(Value);
    }
}
