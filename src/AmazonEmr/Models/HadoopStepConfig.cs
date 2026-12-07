using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record HadoopStepConfig
{
    /// <summary>
    /// The path to the JAR file that runs during the step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Jar")]
    public string? Jar { get; init; }

    /// <summary>
    /// The list of Java properties that are set when the step runs. You can use these properties to pass key-value pairs to your main function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Properties")]
    public IReadOnlyDictionary<string, string>? Properties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The name of the main class in the specified Java file. If not specified, the JAR file should specify a main class in its manifest file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MainClass")]
    public string? MainClass { get; init; }

    /// <summary>
    /// The list of command line arguments to pass to the JAR file's main function for execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Args")]
    public IReadOnlyList<string>? Args { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HadoopStepConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Jar.ValueEquals(other.Jar)
            && Properties.ValueEquals(other.Properties)
            && MainClass.ValueEquals(other.MainClass)
            && Args.ValueEquals(other.Args)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Jar);
        hash.AddValue(Properties);
        hash.AddValue(MainClass);
        hash.AddValue(Args);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
