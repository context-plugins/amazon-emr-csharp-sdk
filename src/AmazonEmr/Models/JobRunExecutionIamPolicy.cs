using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record JobRunExecutionIamPolicy
{
    /// <summary>
    /// An IAM inline policy to use as an execution IAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policy")]
    public string? Policy { get; init; }

    /// <summary>
    /// A list of Amazon Resource Names (ARNs) to use as an execution IAM policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyArns")]
    public IReadOnlyList<string>? PolicyArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobRunExecutionIamPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Policy.ValueEquals(other.Policy)
            && PolicyArns.ValueEquals(other.PolicyArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Policy);
        hash.AddValue(PolicyArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
