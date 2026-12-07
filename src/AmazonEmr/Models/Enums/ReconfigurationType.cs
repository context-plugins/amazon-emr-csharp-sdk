using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Enum;

namespace AmazonEmr.Models.Enums;

/// <summary>
/// Type of reconfiguration requested. Valid values are MERGE and OVERWRITE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReconfigurationType>))]
public sealed class ReconfigurationType : OpenStringEnum<ReconfigurationType>
{
    private ReconfigurationType(string value) : base(value)
    {
    }

    public static readonly ReconfigurationType Overwrite = new("OVERWRITE");

    public static readonly ReconfigurationType Merge = new("MERGE");

    public TResult Match<TResult>(Func<TResult> onOverwrite, Func<TResult> onMerge, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Overwrite => onOverwrite(),
            _ when this == Merge => onMerge(),
            _ => otherwise(Value)
        };

    public void Match(Action onOverwrite, Action onMerge, Action<string> otherwise)
    {
        if (this == Overwrite) onOverwrite();
        else if (this == Merge) onMerge();
        else otherwise(Value);
    }
}
