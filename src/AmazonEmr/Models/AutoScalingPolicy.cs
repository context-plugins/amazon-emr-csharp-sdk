using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record AutoScalingPolicy
{
    [JsonPropertyName("Constraints")]
    public required ScalingConstraints Constraints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scale-in and scale-out rules that comprise the automatic scaling policy.
    /// </summary>
    [JsonPropertyName("Rules")]
    public required IReadOnlyList<ScalingRule> Rules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoScalingPolicy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Constraints.ValueEquals(other.Constraints)
            && Rules.ValueEquals(other.Rules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Constraints);
        hash.AddValue(Rules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
