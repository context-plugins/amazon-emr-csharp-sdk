using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrInstanceGroupApi>))]
public sealed class XAmzTargetAmazonEmrInstanceGroupApi : OpenStringEnum<XAmzTargetAmazonEmrInstanceGroupApi>
{
    private XAmzTargetAmazonEmrInstanceGroupApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrInstanceGroupApi ElasticMapReduceAddInstanceGroups = new(
        "ElasticMapReduce.AddInstanceGroups");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceAddInstanceGroups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceAddInstanceGroups => onElasticMapReduceAddInstanceGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceAddInstanceGroups, Action<string> otherwise)
    {
        if (this == ElasticMapReduceAddInstanceGroups) onElasticMapReduceAddInstanceGroups();
        else otherwise(Value);
    }
}
