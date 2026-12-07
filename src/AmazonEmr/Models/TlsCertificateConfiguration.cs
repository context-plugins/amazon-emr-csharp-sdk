using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record TlsCertificateConfiguration
{
    /// <summary>
    /// The TLS certificate type. Acceptable values: PEM or Custom.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateProviderType")]
    public CertificateProviderType? CertificateProviderType { get; init; }

    /// <summary>
    /// Secrets Manager ARN that contains the public TLS certificate contents, used for communication between the user job and the system job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("publicCertificateSecretArn")]
    public string? PublicCertificateSecretArn { get; init; }

    /// <summary>
    /// Secrets Manager ARN that contains the private TLS certificate contents, used for communication between the user job and the system job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateCertificateSecretArn")]
    public string? PrivateCertificateSecretArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
