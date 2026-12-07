using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record ListStudioSessionMappingsInput
{
    /// <summary>
    /// The ID of the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StudioId")]
    public string? StudioId { get; init; }

    /// <summary>
    /// Specifies whether to return session mappings for users or groups. If not specified, the results include session mapping details for both users and groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdentityType")]
    public IdentityTypeListStudioSessionMappingsInput? IdentityType { get; init; }

    /// <summary>
    /// The pagination token that indicates the set of results to retrieve.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
