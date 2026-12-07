using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record Endpoint
{
    /// <summary>
    /// The ID of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The ARN of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The ID of the endpoint's virtual cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("virtualClusterId")]
    public string? VirtualClusterId { get; init; }

    /// <summary>
    /// The type of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The state of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public StateAmazonEmrEndpointsApi? State { get; init; }

    /// <summary>
    /// The EMR release version to be used for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("releaseLabel")]
    public string? ReleaseLabel { get; init; }

    /// <summary>
    /// The execution role ARN of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionRoleArn")]
    public string? ExecutionRoleArn { get; init; }

    /// <summary>
    /// The certificate ARN of the endpoint. This field is under deprecation and will be removed in future.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateArn")]
    public string? CertificateArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateAuthority")]
    public Certificate? CertificateAuthority { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationOverrides")]
    public ConfigurationOverrides? ConfigurationOverrides { get; init; }

    /// <summary>
    /// The server URL of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverUrl")]
    public string? ServerUrl { get; init; }

    /// <summary>
    /// The authentication proxy URL of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authProxyUrl")]
    public string? AuthProxyUrl { get; init; }

    /// <summary>
    /// The date and time when the endpoint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The security group configuration of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroup")]
    public string? SecurityGroup { get; init; }

    /// <summary>
    /// The subnet IDs of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// Additional details of the endpoint state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateDetails")]
    public string? StateDetails { get; init; }

    /// <summary>
    /// The reasons why the endpoint has failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public FailureReason? FailureReason { get; init; }

    /// <summary>
    /// The tags of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Endpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && VirtualClusterId.ValueEquals(other.VirtualClusterId)
            && Type.ValueEquals(other.Type)
            && State.ValueEquals(other.State)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && CertificateArn.ValueEquals(other.CertificateArn)
            && CertificateAuthority.ValueEquals(other.CertificateAuthority)
            && ConfigurationOverrides.ValueEquals(other.ConfigurationOverrides)
            && ServerUrl.ValueEquals(other.ServerUrl)
            && AuthProxyUrl.ValueEquals(other.AuthProxyUrl)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && SecurityGroup.ValueEquals(other.SecurityGroup)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && StateDetails.ValueEquals(other.StateDetails)
            && FailureReason.ValueEquals(other.FailureReason)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(VirtualClusterId);
        hash.AddValue(Type);
        hash.AddValue(State);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(CertificateArn);
        hash.AddValue(CertificateAuthority);
        hash.AddValue(ConfigurationOverrides);
        hash.AddValue(ServerUrl);
        hash.AddValue(AuthProxyUrl);
        hash.AddValue(CreatedAt);
        hash.AddValue(SecurityGroup);
        hash.AddValue(SubnetIds);
        hash.AddValue(StateDetails);
        hash.AddValue(FailureReason);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
