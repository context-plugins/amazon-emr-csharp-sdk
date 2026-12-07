using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartNotebookExecution>))]
public sealed class XAmzTargetStartNotebookExecution : OpenStringEnum<XAmzTargetStartNotebookExecution>
{
    private XAmzTargetStartNotebookExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartNotebookExecution ElasticMapReduceStartNotebookExecution = new(
        "ElasticMapReduce.StartNotebookExecution");

    public TResult Match<TResult>(Func<TResult> onElasticMapReduceStartNotebookExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ElasticMapReduceStartNotebookExecution => onElasticMapReduceStartNotebookExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onElasticMapReduceStartNotebookExecution, Action<string> otherwise)
    {
        if (this == ElasticMapReduceStartNotebookExecution) onElasticMapReduceStartNotebookExecution();
        else otherwise(Value);
    }
}
