using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetTerminationProtection>))]
public sealed class XAmzTargetSetTerminationProtection : OpenStringEnum<XAmzTargetSetTerminationProtection>
{
    private XAmzTargetSetTerminationProtection(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetTerminationProtection ElasticMapReduceSetTerminationProtection = new(
        "ElasticMapReduce.SetTerminationProtection");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceSetTerminationProtection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceSetTerminationProtection => onElasticMapReduceSetTerminationProtection(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceSetTerminationProtection, Action<string> otherwise)
    {
        if (this == ElasticMapReduceSetTerminationProtection) onElasticMapReduceSetTerminationProtection();
        else otherwise(Value);
    }
}
