using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetBlockPublicAccessConfiguration>))]
public sealed class XAmzTargetGetBlockPublicAccessConfiguration : OpenStringEnum<XAmzTargetGetBlockPublicAccessConfiguration>
{
    private XAmzTargetGetBlockPublicAccessConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetBlockPublicAccessConfiguration ElasticMapReduceGetBlockPublicAccessConfiguration = new(
        "ElasticMapReduce.GetBlockPublicAccessConfiguration");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceGetBlockPublicAccessConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceGetBlockPublicAccessConfiguration => onElasticMapReduceGetBlockPublicAccessConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceGetBlockPublicAccessConfiguration, Action<string> otherwise)
    {
        if (this ==
            ElasticMapReduceGetBlockPublicAccessConfiguration) onElasticMapReduceGetBlockPublicAccessConfiguration();
        else otherwise(Value);
    }
}
