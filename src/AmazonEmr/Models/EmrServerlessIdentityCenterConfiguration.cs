using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EmrServerlessIdentityCenterConfiguration
{
    /// <summary>
    /// The ARN of the IAM Identity Center instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityCenterInstanceArn")]
    public string? IdentityCenterInstanceArn { get; init; }

    /// <summary>
    /// The ARN of the EMR Serverless created IAM Identity Center Application that provides trusted-identity propagation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identityCenterApplicationArn")]
    public string? IdentityCenterApplicationArn { get; init; }

    /// <summary>
    /// Enables user background sessions for this application so Livy sessions can continue running after users log out of their interactive notebook or their Identity Center sessions expire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userBackgroundSessionsEnabled")]
    public bool? UserBackgroundSessionsEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
