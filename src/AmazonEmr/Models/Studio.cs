using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record Studio
{
    /// <summary>
    /// The ID of the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StudioId")]
    public string? StudioId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StudioArn")]
    public string? StudioArn { get; init; }

    /// <summary>
    /// The name of the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The detailed description of the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies whether the Amazon EMR Studio authenticates users with IAM or IAM Identity Center.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthMode")]
    public AuthModeStudio? AuthMode { get; init; }

    /// <summary>
    /// The ID of the VPC associated with the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The list of IDs of the subnets associated with the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The name of the IAM role assumed by the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceRole")]
    public string? ServiceRole { get; init; }

    /// <summary>
    /// The name of the IAM role assumed by users logged in to the Amazon EMR Studio. A Studio only requires a UserRole when you use IAM authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserRole")]
    public string? UserRole { get; init; }

    /// <summary>
    /// The ID of the Workspace security group associated with the Amazon EMR Studio. The Workspace security group allows outbound network traffic to resources in the Engine security group and to the internet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkspaceSecurityGroupId")]
    public string? WorkspaceSecurityGroupId { get; init; }

    /// <summary>
    /// The ID of the Engine security group associated with the Amazon EMR Studio. The Engine security group allows inbound network traffic from resources in the Workspace security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineSecurityGroupId")]
    public string? EngineSecurityGroupId { get; init; }

    /// <summary>
    /// The unique access URL of the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Url")]
    public string? Url { get; init; }

    /// <summary>
    /// The time the Amazon EMR Studio was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The Amazon S3 location to back up Amazon EMR Studio Workspaces and notebook files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultS3Location")]
    public string? DefaultS3Location { get; init; }

    /// <summary>
    /// Your identity provider's authentication endpoint. Amazon EMR Studio redirects federated users to this endpoint for authentication when logging in to a Studio with the Studio URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdpAuthUrl")]
    public string? IdpAuthUrl { get; init; }

    /// <summary>
    /// The name of your identity provider's RelayState parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdpRelayStateParameterName")]
    public string? IdpRelayStateParameterName { get; init; }

    /// <summary>
    /// A list of tags associated with the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ARN of the IAM Identity Center instance the Studio application belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdcInstanceArn")]
    public string? IdcInstanceArn { get; init; }

    /// <summary>
    /// Indicates whether the Studio has Trusted identity propagation enabled. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustedIdentityPropagationEnabled")]
    public bool? TrustedIdentityPropagationEnabled { get; init; }

    /// <summary>
    /// Indicates whether the Studio has REQUIRED or OPTIONAL IAM Identity Center user assignment. If the value is set to REQUIRED, users must be explicitly assigned to the Studio application to access the Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdcUserAssignment")]
    public IdcUserAssignmentStudio? IdcUserAssignment { get; init; }

    /// <summary>
    /// The KMS key identifier (ARN) used to encrypt Amazon EMR Studio workspace and notebook files when backed up to Amazon S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Studio? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StudioId.ValueEquals(other.StudioId)
            && StudioArn.ValueEquals(other.StudioArn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && AuthMode.ValueEquals(other.AuthMode)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && ServiceRole.ValueEquals(other.ServiceRole)
            && UserRole.ValueEquals(other.UserRole)
            && WorkspaceSecurityGroupId.ValueEquals(other.WorkspaceSecurityGroupId)
            && EngineSecurityGroupId.ValueEquals(other.EngineSecurityGroupId)
            && Url.ValueEquals(other.Url)
            && CreationTime.ValueEquals(other.CreationTime)
            && DefaultS3Location.ValueEquals(other.DefaultS3Location)
            && IdpAuthUrl.ValueEquals(other.IdpAuthUrl)
            && IdpRelayStateParameterName.ValueEquals(other.IdpRelayStateParameterName)
            && Tags.ValueEquals(other.Tags)
            && IdcInstanceArn.ValueEquals(other.IdcInstanceArn)
            && TrustedIdentityPropagationEnabled.ValueEquals(other.TrustedIdentityPropagationEnabled)
            && IdcUserAssignment.ValueEquals(other.IdcUserAssignment)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StudioId);
        hash.AddValue(StudioArn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(AuthMode);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetIds);
        hash.AddValue(ServiceRole);
        hash.AddValue(UserRole);
        hash.AddValue(WorkspaceSecurityGroupId);
        hash.AddValue(EngineSecurityGroupId);
        hash.AddValue(Url);
        hash.AddValue(CreationTime);
        hash.AddValue(DefaultS3Location);
        hash.AddValue(IdpAuthUrl);
        hash.AddValue(IdpRelayStateParameterName);
        hash.AddValue(Tags);
        hash.AddValue(IdcInstanceArn);
        hash.AddValue(TrustedIdentityPropagationEnabled);
        hash.AddValue(IdcUserAssignment);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
