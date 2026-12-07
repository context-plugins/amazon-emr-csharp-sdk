using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record ManagedLogs
{
    /// <summary>
    /// Determines whether Amazon Web Services can retain logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowAWSToRetainLogs")]
    public AllowAwsToRetainLogs? AllowAwsToRetainLogs { get; init; }

    /// <summary>
    /// The Amazon resource name (ARN) of the encryption key for logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
