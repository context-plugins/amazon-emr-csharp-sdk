using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAutoTerminationPolicy>))]
public sealed class XAmzTargetPutAutoTerminationPolicy : OpenStringEnum<XAmzTargetPutAutoTerminationPolicy>
{
    private XAmzTargetPutAutoTerminationPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAutoTerminationPolicy ElasticMapReducePutAutoTerminationPolicy = new(
        "ElasticMapReduce.PutAutoTerminationPolicy");

    public TResult Match<TResult>(Func<TResult> onElasticMapReducePutAutoTerminationPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReducePutAutoTerminationPolicy => onElasticMapReducePutAutoTerminationPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReducePutAutoTerminationPolicy, Action<string> otherwise)
    {
        if (this == ElasticMapReducePutAutoTerminationPolicy) onElasticMapReducePutAutoTerminationPolicy();
        else otherwise(Value);
    }
}
