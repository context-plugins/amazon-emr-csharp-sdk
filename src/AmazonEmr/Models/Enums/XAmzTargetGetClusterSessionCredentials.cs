using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetClusterSessionCredentials>))]
public sealed class XAmzTargetGetClusterSessionCredentials : OpenStringEnum<XAmzTargetGetClusterSessionCredentials>
{
    private XAmzTargetGetClusterSessionCredentials(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetClusterSessionCredentials ElasticMapReduceGetClusterSessionCredentials = new(
        "ElasticMapReduce.GetClusterSessionCredentials");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceGetClusterSessionCredentials,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceGetClusterSessionCredentials => onElasticMapReduceGetClusterSessionCredentials(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceGetClusterSessionCredentials, Action<string> otherwise)
    {
        if (this == ElasticMapReduceGetClusterSessionCredentials) onElasticMapReduceGetClusterSessionCredentials();
        else otherwise(Value);
    }
}
