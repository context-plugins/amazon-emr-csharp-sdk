using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonEmrSecurityConfigurationApi>))]
public sealed class XAmzTargetAmazonEmrSecurityConfigurationApi : OpenStringEnum<XAmzTargetAmazonEmrSecurityConfigurationApi>
{
    private XAmzTargetAmazonEmrSecurityConfigurationApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonEmrSecurityConfigurationApi ElasticMapReduceCreateSecurityConfiguration = new(
        "ElasticMapReduce.CreateSecurityConfiguration");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceCreateSecurityConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReduceCreateSecurityConfiguration => onElasticMapReduceCreateSecurityConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceCreateSecurityConfiguration, Action<string> otherwise)
    {
        if (this == ElasticMapReduceCreateSecurityConfiguration) onElasticMapReduceCreateSecurityConfiguration();
        else otherwise(Value);
    }
}
