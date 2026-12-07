using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record CreateStudioInput
{
    /// <summary>
    /// A descriptive name for the Amazon EMR Studio.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A detailed description of the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies whether the Studio authenticates users using IAM or IAM Identity Center.
    /// </summary>
    [JsonPropertyName("AuthMode")]
    public required AuthMode AuthMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon Virtual Private Cloud (Amazon VPC) to associate with the Studio.
    /// </summary>
    [JsonPropertyName("VpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of subnet IDs to associate with the Amazon EMR Studio. A Studio can have a maximum of 5 subnets. The subnets must belong to the VPC specified by VpcId. Studio users can create a Workspace in any of the specified subnets.
    /// </summary>
    [JsonPropertyName("SubnetIds")]
    public required IReadOnlyList<string> SubnetIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM role that the Amazon EMR Studio assumes. The service role provides a way for Amazon EMR Studio to interoperate with other Amazon Web Services services.
    /// </summary>
    [JsonPropertyName("ServiceRole")]
    public required string ServiceRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IAM user role that users and groups assume when logged in to an Amazon EMR Studio. Only specify a UserRole when you use IAM Identity Center authentication. The permissions attached to the UserRole can be scoped down for each user or group using session policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserRole")]
    public string? UserRole { get; init; }

    /// <summary>
    /// The ID of the Amazon EMR Studio Workspace security group. The Workspace security group allows outbound network traffic to resources in the Engine security group, and it must be in the same VPC specified by VpcId.
    /// </summary>
    [JsonPropertyName("WorkspaceSecurityGroupId")]
    public required string WorkspaceSecurityGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the Amazon EMR Studio Engine security group. The Engine security group allows inbound network traffic from the Workspace security group, and it must be in the same VPC specified by VpcId.
    /// </summary>
    [JsonPropertyName("EngineSecurityGroupId")]
    public required string EngineSecurityGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon S3 location to back up Amazon EMR Studio Workspaces and notebook files.
    /// </summary>
    [JsonPropertyName("DefaultS3Location")]
    public required string DefaultS3Location
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authentication endpoint of your identity provider (IdP). Specify this value when you use IAM authentication and want to let federated users log in to a Studio with the Studio URL and credentials from your IdP. Amazon EMR Studio redirects users to this endpoint to enter credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdpAuthUrl")]
    public string? IdpAuthUrl { get; init; }

    /// <summary>
    /// The name that your identity provider (IdP) uses for its RelayState parameter. For example, RelayState or TargetSource. Specify this value when you use IAM authentication and want to let federated users log in to a Studio using the Studio URL. The RelayState parameter differs by IdP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdpRelayStateParameterName")]
    public string? IdpRelayStateParameterName { get; init; }

    /// <summary>
    /// A list of tags to associate with the Amazon EMR Studio. Tags are user-defined key-value pairs that consist of a required key string with a maximum of 128 characters, and an optional value string with a maximum of 256 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// A Boolean indicating whether to enable Trusted identity propagation for the Studio. The default value is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrustedIdentityPropagationEnabled")]
    public bool? TrustedIdentityPropagationEnabled { get; init; }

    /// <summary>
    /// Specifies whether IAM Identity Center user assignment is REQUIRED or OPTIONAL. If the value is set to REQUIRED, users must be explicitly assigned to the Studio application to access the Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdcUserAssignment")]
    public IdcUserAssignment? IdcUserAssignment { get; init; }

    /// <summary>
    /// The ARN of the IAM Identity Center instance to create the Studio application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdcInstanceArn")]
    public string? IdcInstanceArn { get; init; }

    /// <summary>
    /// The KMS key identifier (ARN) used to encrypt Amazon EMR Studio workspace and notebook files when backed up to Amazon S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateStudioInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && AuthMode.ValueEquals(other.AuthMode)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && ServiceRole.ValueEquals(other.ServiceRole)
            && UserRole.ValueEquals(other.UserRole)
            && WorkspaceSecurityGroupId.ValueEquals(other.WorkspaceSecurityGroupId)
            && EngineSecurityGroupId.ValueEquals(other.EngineSecurityGroupId)
            && DefaultS3Location.ValueEquals(other.DefaultS3Location)
            && IdpAuthUrl.ValueEquals(other.IdpAuthUrl)
            && IdpRelayStateParameterName.ValueEquals(other.IdpRelayStateParameterName)
            && Tags.ValueEquals(other.Tags)
            && TrustedIdentityPropagationEnabled.ValueEquals(other.TrustedIdentityPropagationEnabled)
            && IdcUserAssignment.ValueEquals(other.IdcUserAssignment)
            && IdcInstanceArn.ValueEquals(other.IdcInstanceArn)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(AuthMode);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetIds);
        hash.AddValue(ServiceRole);
        hash.AddValue(UserRole);
        hash.AddValue(WorkspaceSecurityGroupId);
        hash.AddValue(EngineSecurityGroupId);
        hash.AddValue(DefaultS3Location);
        hash.AddValue(IdpAuthUrl);
        hash.AddValue(IdpRelayStateParameterName);
        hash.AddValue(Tags);
        hash.AddValue(TrustedIdentityPropagationEnabled);
        hash.AddValue(IdcUserAssignment);
        hash.AddValue(IdcInstanceArn);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
