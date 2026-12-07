using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListReleaseLabels>))]
public sealed class XAmzTargetListReleaseLabels : OpenStringEnum<XAmzTargetListReleaseLabels>
{
    private XAmzTargetListReleaseLabels(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListReleaseLabels ElasticMapReduceListReleaseLabels = new(
        "ElasticMapReduce.ListReleaseLabels");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListReleaseLabels, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListReleaseLabels => onElasticMapReduceListReleaseLabels(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListReleaseLabels, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListReleaseLabels) onElasticMapReduceListReleaseLabels();
        else otherwise(Value);
    }
}
