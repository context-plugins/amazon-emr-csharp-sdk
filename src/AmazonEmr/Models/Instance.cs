using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Models.Enums;

namespace AmazonEmr.Models;

public record Instance
{
    /// <summary>
    /// The unique identifier for the instance in Amazon EMR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The unique identifier of the instance in Amazon EC2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ec2InstanceId")]
    public string? Ec2InstanceId { get; init; }

    /// <summary>
    /// The public DNS name of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicDnsName")]
    public string? PublicDnsName { get; init; }

    /// <summary>
    /// The public IP address of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIpAddress")]
    public string? PublicIpAddress { get; init; }

    /// <summary>
    /// The private DNS name of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsName")]
    public string? PrivateDnsName { get; init; }

    /// <summary>
    /// The private IP address of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public InstanceStatus? Status { get; init; }

    /// <summary>
    /// The identifier of the instance group to which this instance belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGroupId")]
    public string? InstanceGroupId { get; init; }

    /// <summary>
    /// The unique identifier of the instance fleet to which an Amazon EC2 instance belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFleetId")]
    public string? InstanceFleetId { get; init; }

    /// <summary>
    /// The instance purchasing option. Valid values are ON_DEMAND or SPOT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Market")]
    public MarketInstance? Market { get; init; }

    /// <summary>
    /// The Amazon EC2 instance type, for example m3.xlarge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The list of Amazon EBS volumes that are attached to this instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsVolumes")]
    public IReadOnlyList<EbsVolume>? EbsVolumes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Instance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Ec2InstanceId.ValueEquals(other.Ec2InstanceId)
            && PublicDnsName.ValueEquals(other.PublicDnsName)
            && PublicIpAddress.ValueEquals(other.PublicIpAddress)
            && PrivateDnsName.ValueEquals(other.PrivateDnsName)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && Status.ValueEquals(other.Status)
            && InstanceGroupId.ValueEquals(other.InstanceGroupId)
            && InstanceFleetId.ValueEquals(other.InstanceFleetId)
            && Market.ValueEquals(other.Market)
            && InstanceType.ValueEquals(other.InstanceType)
            && EbsVolumes.ValueEquals(other.EbsVolumes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Ec2InstanceId);
        hash.AddValue(PublicDnsName);
        hash.AddValue(PublicIpAddress);
        hash.AddValue(PrivateDnsName);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(Status);
        hash.AddValue(InstanceGroupId);
        hash.AddValue(InstanceFleetId);
        hash.AddValue(Market);
        hash.AddValue(InstanceType);
        hash.AddValue(EbsVolumes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
