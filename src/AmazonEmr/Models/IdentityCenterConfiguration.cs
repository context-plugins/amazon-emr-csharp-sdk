using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record IdentityCenterConfiguration
{
    /// <summary>
    /// Specifies whether Identity Center is enabled for the security configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enableIdentityCenter")]
    public bool? EnableIdentityCenter { get; init; }

    /// <summary>
    /// Specifies whether user assignment is required for the Identity Center application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityCenterApplicationAssignmentRequired")]
    public bool? IdentityCenterApplicationAssignmentRequired { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Identity Center instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityCenterInstanceARN")]
    public string? IdentityCenterInstanceArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon EMR Identity Center application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emrIdentityCenterApplicationARN")]
    public string? EmrIdentityCenterApplicationArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
