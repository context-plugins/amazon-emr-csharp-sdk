using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListInstanceGroups>))]
public sealed class XAmzTargetListInstanceGroups : OpenStringEnum<XAmzTargetListInstanceGroups>
{
    private XAmzTargetListInstanceGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListInstanceGroups ElasticMapReduceListInstanceGroups = new(
        "ElasticMapReduce.ListInstanceGroups");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListInstanceGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListInstanceGroups => onElasticMapReduceListInstanceGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListInstanceGroups, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListInstanceGroups) onElasticMapReduceListInstanceGroups();
        else otherwise(Value);
    }
}
