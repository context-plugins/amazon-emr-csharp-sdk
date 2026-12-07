using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget ElasticMapReduceGetAutoTerminationPolicy = new(
        "ElasticMapReduce.GetAutoTerminationPolicy");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceGetAutoTerminationPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceGetAutoTerminationPolicy => onElasticMapReduceGetAutoTerminationPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceGetAutoTerminationPolicy, Action<string> otherwise)
    {
        if (this == ElasticMapReduceGetAutoTerminationPolicy) onElasticMapReduceGetAutoTerminationPolicy();
        else otherwise(Value);
    }
}
