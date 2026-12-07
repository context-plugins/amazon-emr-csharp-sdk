using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record CancelStepsOutput
{
    /// <summary>
    /// A list of CancelStepsInfo, which shows the status of specified cancel requests for each StepID specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CancelStepsInfoList")]
    public IReadOnlyList<CancelStepsInfo>? CancelStepsInfoList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CancelStepsOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CancelStepsInfoList.ValueEquals(other.CancelStepsInfoList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CancelStepsInfoList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
