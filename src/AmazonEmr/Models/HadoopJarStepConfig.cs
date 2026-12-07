using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record HadoopJarStepConfig
{
    /// <summary>
    /// A list of Java properties that are set when the step runs. You can use these properties to pass key-value pairs to your main function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Properties")]
    public IReadOnlyList<KeyValue>? Properties { get; init; }

    /// <summary>
    /// A path to a JAR file run during the step.
    /// </summary>
    [JsonPropertyName("Jar")]
    public required string Jar
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the main class in the specified Java file. If not specified, the JAR file should specify a Main-Class in its manifest file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MainClass")]
    public string? MainClass { get; init; }

    /// <summary>
    /// A list of command line arguments passed to the JAR file's main function when executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Args")]
    public IReadOnlyList<string>? Args { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HadoopJarStepConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Properties.ValueEquals(other.Properties)
            && Jar.ValueEquals(other.Jar)
            && MainClass.ValueEquals(other.MainClass)
            && Args.ValueEquals(other.Args)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Properties);
        hash.AddValue(Jar);
        hash.AddValue(MainClass);
        hash.AddValue(Args);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
