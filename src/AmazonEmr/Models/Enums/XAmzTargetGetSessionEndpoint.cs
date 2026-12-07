using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSessionEndpoint>))]
public sealed class XAmzTargetGetSessionEndpoint : OpenStringEnum<XAmzTargetGetSessionEndpoint>
{
    private XAmzTargetGetSessionEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSessionEndpoint ElasticMapReduceGetSessionEndpoint = new(
        "ElasticMapReduce.GetSessionEndpoint");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceGetSessionEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceGetSessionEndpoint => onElasticMapReduceGetSessionEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceGetSessionEndpoint, Action<string> otherwise)
    {
        if (this == ElasticMapReduceGetSessionEndpoint) onElasticMapReduceGetSessionEndpoint();
        else otherwise(Value);
    }
}
