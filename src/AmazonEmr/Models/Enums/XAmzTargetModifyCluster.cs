using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetModifyCluster>))]
public sealed class XAmzTargetModifyCluster : OpenStringEnum<XAmzTargetModifyCluster>
{
    private XAmzTargetModifyCluster(string value) : base(value)
    {
    }

    public static readonly XAmzTargetModifyCluster ElasticMapReduceModifyCluster = new(
        "ElasticMapReduce.ModifyCluster");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceModifyCluster, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceModifyCluster => onElasticMapReduceModifyCluster(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceModifyCluster, Action<string> otherwise)
    {
        if (this == ElasticMapReduceModifyCluster) onElasticMapReduceModifyCluster();
        else otherwise(Value);
    }
}
