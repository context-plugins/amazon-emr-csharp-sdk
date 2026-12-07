using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyInstanceFleet>))]
public sealed class XAmzTargetModifyInstanceFleet : OpenStringEnum<XAmzTargetModifyInstanceFleet>
{
    private XAmzTargetModifyInstanceFleet(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyInstanceFleet ElasticMapReduceModifyInstanceFleet = new(
        "ElasticMapReduce.ModifyInstanceFleet");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceModifyInstanceFleet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceModifyInstanceFleet => onElasticMapReduceModifyInstanceFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceModifyInstanceFleet, Action<string> otherwise)
    {
        if (this == ElasticMapReduceModifyInstanceFleet) onElasticMapReduceModifyInstanceFleet();
        else otherwise(Value);
    }
}
