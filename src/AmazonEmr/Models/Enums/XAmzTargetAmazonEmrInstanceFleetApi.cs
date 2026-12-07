using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrInstanceFleetApi>))]
public sealed class XAmzTargetAmazonEmrInstanceFleetApi : OpenStringEnum<XAmzTargetAmazonEmrInstanceFleetApi>
{
    private XAmzTargetAmazonEmrInstanceFleetApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrInstanceFleetApi ElasticMapReduceAddInstanceFleet = new(
        "ElasticMapReduce.AddInstanceFleet");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceAddInstanceFleet, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceAddInstanceFleet => onElasticMapReduceAddInstanceFleet(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceAddInstanceFleet, Action<string> otherwise)
    {
        if (this == ElasticMapReduceAddInstanceFleet) onElasticMapReduceAddInstanceFleet();
        else otherwise(Value);
    }
}
