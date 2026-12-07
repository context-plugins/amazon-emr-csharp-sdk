using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutBlockPublicAccessConfiguration>))]
public sealed class XAmzTargetPutBlockPublicAccessConfiguration : OpenStringEnum<XAmzTargetPutBlockPublicAccessConfiguration>
{
    private XAmzTargetPutBlockPublicAccessConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutBlockPublicAccessConfiguration ElasticMapReducePutBlockPublicAccessConfiguration = new(
        "ElasticMapReduce.PutBlockPublicAccessConfiguration");

    public TResult Match<TResult>(Func<TResult> onElasticMapReducePutBlockPublicAccessConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ElasticMapReducePutBlockPublicAccessConfiguration => onElasticMapReducePutBlockPublicAccessConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReducePutBlockPublicAccessConfiguration, Action<string> otherwise)
    {
        if (this ==
            ElasticMapReducePutBlockPublicAccessConfiguration) onElasticMapReducePutBlockPublicAccessConfiguration();
        else otherwise(Value);
    }
}
