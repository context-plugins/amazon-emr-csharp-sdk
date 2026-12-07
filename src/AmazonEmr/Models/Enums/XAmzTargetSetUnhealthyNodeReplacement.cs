using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetUnhealthyNodeReplacement>))]
public sealed class XAmzTargetSetUnhealthyNodeReplacement : OpenStringEnum<XAmzTargetSetUnhealthyNodeReplacement>
{
    private XAmzTargetSetUnhealthyNodeReplacement(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetUnhealthyNodeReplacement ElasticMapReduceSetUnhealthyNodeReplacement = new(
        "ElasticMapReduce.SetUnhealthyNodeReplacement");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceSetUnhealthyNodeReplacement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceSetUnhealthyNodeReplacement => onElasticMapReduceSetUnhealthyNodeReplacement(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceSetUnhealthyNodeReplacement, Action<string> otherwise)
    {
        if (this == ElasticMapReduceSetUnhealthyNodeReplacement) onElasticMapReduceSetUnhealthyNodeReplacement();
        else otherwise(Value);
    }
}
