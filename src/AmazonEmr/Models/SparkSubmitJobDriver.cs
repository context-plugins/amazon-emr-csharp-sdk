using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SparkSubmitJobDriver
{
    /// <summary>
    /// The entry point of job application.
    /// </summary>
    [JsonPropertyName("entryPoint")]
    public required string EntryPoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The arguments for job application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entryPointArguments")]
    public IReadOnlyList<string>? EntryPointArguments { get; init; }

    /// <summary>
    /// The Spark submit parameters that are used for job runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sparkSubmitParameters")]
    public string? SparkSubmitParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SparkSubmitJobDriver? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntryPoint.ValueEquals(other.EntryPoint)
            && EntryPointArguments.ValueEquals(other.EntryPointArguments)
            && SparkSubmitParameters.ValueEquals(other.SparkSubmitParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntryPoint);
        hash.AddValue(EntryPointArguments);
        hash.AddValue(SparkSubmitParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
