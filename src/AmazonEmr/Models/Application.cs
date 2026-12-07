using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record Application
{
    /// <summary>
    /// The name of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The version of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public string? Version { get; init; }

    /// <summary>
    /// Arguments for Amazon EMR to pass to the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Args")]
    public IReadOnlyList<string>? Args { get; init; }

    /// <summary>
    /// This option is for advanced users only. This is meta information about third-party applications that third-party vendors use for testing purposes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalInfo")]
    public IReadOnlyDictionary<string, string>? AdditionalInfo
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Application? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Version.ValueEquals(other.Version)
            && Args.ValueEquals(other.Args)
            && AdditionalInfo.ValueEquals(other.AdditionalInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Version);
        hash.AddValue(Args);
        hash.AddValue(AdditionalInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
