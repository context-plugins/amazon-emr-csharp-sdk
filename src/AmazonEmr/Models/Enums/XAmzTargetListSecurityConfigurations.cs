using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListSecurityConfigurations>))]
public sealed class XAmzTargetListSecurityConfigurations : OpenStringEnum<XAmzTargetListSecurityConfigurations>
{
    private XAmzTargetListSecurityConfigurations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListSecurityConfigurations ElasticMapReduceListSecurityConfigurations = new(
        "ElasticMapReduce.ListSecurityConfigurations");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceListSecurityConfigurations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceListSecurityConfigurations => onElasticMapReduceListSecurityConfigurations(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceListSecurityConfigurations, Action<string> otherwise)
    {
        if (this == ElasticMapReduceListSecurityConfigurations) onElasticMapReduceListSecurityConfigurations();
        else otherwise(Value);
    }
}
