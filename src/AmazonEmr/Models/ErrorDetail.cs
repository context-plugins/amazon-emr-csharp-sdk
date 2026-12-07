using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ErrorDetail
{
    /// <summary>
    /// The name or code associated with the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public string? ErrorCode { get; init; }

    /// <summary>
    /// A list of key value pairs that provides contextual information about why an error occured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorData")]
    public IReadOnlyList<string>? ErrorData { get; init; }

    /// <summary>
    /// A message that describes the error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ErrorDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ErrorCode.ValueEquals(other.ErrorCode)
            && ErrorData.ValueEquals(other.ErrorData)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ErrorCode);
        hash.AddValue(ErrorData);
        hash.AddValue(ErrorMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
