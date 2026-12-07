using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record LakeFormationConfiguration
{
    /// <summary>
    /// The session tag to authorize Amazon EMR on EKS for API calls to Lake Formation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authorizedSessionTagValue")]
    public string? AuthorizedSessionTagValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secureNamespaceInfo")]
    public SecureNamespaceInfo? SecureNamespaceInfo { get; init; }

    /// <summary>
    /// The query engine IAM role ARN that is tied to the secure Spark job. The QueryEngine role assumes the JobExecutionRole to execute all the Lake Formation calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryEngineRoleArn")]
    public string? QueryEngineRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
