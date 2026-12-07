using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteSecurityConfiguration>))]
public sealed class XAmzTargetDeleteSecurityConfiguration : OpenStringEnum<XAmzTargetDeleteSecurityConfiguration>
{
    private XAmzTargetDeleteSecurityConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteSecurityConfiguration ElasticMapReduceDeleteSecurityConfiguration = new(
        "ElasticMapReduce.DeleteSecurityConfiguration");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceDeleteSecurityConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceDeleteSecurityConfiguration => onElasticMapReduceDeleteSecurityConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceDeleteSecurityConfiguration, Action<string> otherwise)
    {
        if (this == ElasticMapReduceDeleteSecurityConfiguration) onElasticMapReduceDeleteSecurityConfiguration();
        else otherwise(Value);
    }
}
