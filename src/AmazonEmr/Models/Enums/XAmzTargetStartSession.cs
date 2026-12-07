using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartSession>))]
public sealed class XAmzTargetStartSession : OpenStringEnum<XAmzTargetStartSession>
{
    private XAmzTargetStartSession(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartSession ElasticMapReduceStartSession = new("ElasticMapReduce.StartSession");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceStartSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceStartSession => onElasticMapReduceStartSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceStartSession, Action<string> otherwise)
    {
        if (this == ElasticMapReduceStartSession) onElasticMapReduceStartSession();
        else otherwise(Value);
    }
}
