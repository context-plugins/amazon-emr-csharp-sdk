using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyInstanceGroups>))]
public sealed class XAmzTargetModifyInstanceGroups : OpenStringEnum<XAmzTargetModifyInstanceGroups>
{
    private XAmzTargetModifyInstanceGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyInstanceGroups ElasticMapReduceModifyInstanceGroups = new(
        "ElasticMapReduce.ModifyInstanceGroups");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceModifyInstanceGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceModifyInstanceGroups => onElasticMapReduceModifyInstanceGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceModifyInstanceGroups, Action<string> otherwise)
    {
        if (this == ElasticMapReduceModifyInstanceGroups) onElasticMapReduceModifyInstanceGroups();
        else otherwise(Value);
    }
}
