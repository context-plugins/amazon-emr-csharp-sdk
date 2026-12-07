using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EmrContainersInternalServerExceptionError
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
