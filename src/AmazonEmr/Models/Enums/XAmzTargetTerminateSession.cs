using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTerminateSession>))]
public sealed class XAmzTargetTerminateSession : OpenStringEnum<XAmzTargetTerminateSession>
{
    private XAmzTargetTerminateSession(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTerminateSession ElasticMapReduceTerminateSession = new(
        "ElasticMapReduce.TerminateSession");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceTerminateSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceTerminateSession => onElasticMapReduceTerminateSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceTerminateSession, Action<string> otherwise)
    {
        if (this == ElasticMapReduceTerminateSession) onElasticMapReduceTerminateSession();
        else otherwise(Value);
    }
}
