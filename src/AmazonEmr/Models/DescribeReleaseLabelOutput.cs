using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record DescribeReleaseLabelOutput
{
    /// <summary>
    /// The target release label described in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReleaseLabel")]
    public string? ReleaseLabel { get; init; }

    /// <summary>
    /// The list of applications available for the target release label. Name is the name of the application. Version is the concise version of the application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Applications")]
    public IReadOnlyList<SimplifiedApplication>? Applications { get; init; }

    /// <summary>
    /// The pagination token. Reserved for future use. Currently set to null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The list of available Amazon Linux release versions for an Amazon EMR release. Contains a Label field that is formatted as shown in Amazon Linux 2 Release Notes . For example, 2.0.20220218.1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableOSReleases")]
    public IReadOnlyList<OsRelease>? AvailableOsReleases { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeReleaseLabelOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && Applications.ValueEquals(other.Applications)
            && NextToken.ValueEquals(other.NextToken)
            && AvailableOsReleases.ValueEquals(other.AvailableOsReleases)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(Applications);
        hash.AddValue(NextToken);
        hash.AddValue(AvailableOsReleases);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
