using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record NetworkConfiguration
{
    /// <summary>
    /// The array of subnet Ids for customer VPC connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The array of security group Ids for customer VPC connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetIds.ValueEquals(other.SubnetIds)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetIds);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
