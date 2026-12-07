using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record ListSessionsInput
{
    /// <summary>
    /// The ID of the cluster to list sessions for.
    /// </summary>
    [JsonPropertyName("ClusterId")]
    public required string ClusterId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional filter that limits the results to sessions in the specified states.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SessionStates")]
    public IReadOnlyList<SessionState>? SessionStates { get; init; }

    /// <summary>
    /// The pagination token returned by a previous ListSessions call. Use it to retrieve the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of sessions to return in each page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListSessionsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClusterId.ValueEquals(other.ClusterId)
            && SessionStates.ValueEquals(other.SessionStates)
            && NextToken.ValueEquals(other.NextToken)
            && MaxResults.ValueEquals(other.MaxResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClusterId);
        hash.AddValue(SessionStates);
        hash.AddValue(NextToken);
        hash.AddValue(MaxResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
