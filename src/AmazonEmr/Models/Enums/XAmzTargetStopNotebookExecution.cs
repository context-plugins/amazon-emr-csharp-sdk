using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopNotebookExecution>))]
public sealed class XAmzTargetStopNotebookExecution : OpenStringEnum<XAmzTargetStopNotebookExecution>
{
    private XAmzTargetStopNotebookExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopNotebookExecution ElasticMapReduceStopNotebookExecution = new(
        "ElasticMapReduce.StopNotebookExecution");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceStopNotebookExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceStopNotebookExecution => onElasticMapReduceStopNotebookExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceStopNotebookExecution, Action<string> otherwise)
    {
        if (this == ElasticMapReduceStopNotebookExecution) onElasticMapReduceStopNotebookExecution();
        else otherwise(Value);
    }
}
