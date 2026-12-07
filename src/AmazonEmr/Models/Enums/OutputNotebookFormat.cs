using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// The output format for the notebook execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutputNotebookFormat>))]
public sealed class OutputNotebookFormat : OpenStringEnum<OutputNotebookFormat>
{
    private OutputNotebookFormat(string value) : base(value)
    {
    }

    public static readonly OutputNotebookFormat Html = new("HTML");

    public TResult Match<TResult>(Func<TResult> onHtml, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Html => onHtml(),
            _ => otherwise(Value)
        };

    public void Match(Action onHtml, Action<string> otherwise)
    {
        if (this == Html) onHtml();
        else otherwise(Value);
    }
}
