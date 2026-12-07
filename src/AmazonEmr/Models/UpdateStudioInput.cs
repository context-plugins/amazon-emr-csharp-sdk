using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record UpdateStudioInput
{
    /// <summary>
    /// The ID of the Amazon EMR Studio to update.
    /// </summary>
    [JsonPropertyName("StudioId")]
    public required string StudioId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A descriptive name for the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// A detailed description to assign to the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// A list of subnet IDs to associate with the Amazon EMR Studio. The list can include new subnet IDs, but must also include all of the subnet IDs previously associated with the Studio. The list order does not matter. A Studio can have a maximum of 5 subnets. The subnets must belong to the same VPC as the Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The Amazon S3 location to back up Workspaces and notebook files for the Amazon EMR Studio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultS3Location")]
    public string? DefaultS3Location { get; init; }

    /// <summary>
    /// The KMS key identifier (ARN) used to encrypt Amazon EMR Studio workspace and notebook files when backed up to Amazon S3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKeyArn")]
    public string? EncryptionKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateStudioInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StudioId.ValueEquals(other.StudioId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && DefaultS3Location.ValueEquals(other.DefaultS3Location)
            && EncryptionKeyArn.ValueEquals(other.EncryptionKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StudioId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SubnetIds);
        hash.AddValue(DefaultS3Location);
        hash.AddValue(EncryptionKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
