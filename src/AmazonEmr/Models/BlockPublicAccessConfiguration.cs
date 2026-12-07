using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record BlockPublicAccessConfiguration
{
    /// <summary>
    /// Indicates whether Amazon EMR block public access is enabled (true) or disabled (false). By default, the value is false for accounts that have created Amazon EMR clusters before July 2019. For accounts created after this, the default is true.
    /// </summary>
    [JsonPropertyName("BlockPublicSecurityGroupRules")]
    public required bool BlockPublicSecurityGroupRules { get; init; }

    /// <summary>
    /// Specifies ports and port ranges that are permitted to have security group rules that allow inbound traffic from all public sources. For example, if Port 23 (Telnet) is specified for PermittedPublicSecurityGroupRuleRanges, Amazon EMR allows cluster creation if a security group associated with the cluster has a rule that allows inbound traffic on Port 23 from IPv4 0.0.0.0/0 or IPv6 port ::/0 as the source. By default, Port 22, which is used for SSH access to the cluster Amazon EC2 instances, is in the list of PermittedPublicSecurityGroupRuleRanges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermittedPublicSecurityGroupRuleRanges")]
    public IReadOnlyList<PortRange>? PermittedPublicSecurityGroupRuleRanges { get; init; }

    /// <summary>
    /// The classification within a configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Classification")]
    public string? Classification { get; init; }

    /// <summary>
    /// A list of additional configurations to apply within a configuration object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configurations")]
    public IReadOnlyList<ConfigurationModel>? Configurations { get; init; }

    /// <summary>
    /// A set of properties specified within a configuration classification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Properties")]
    public IReadOnlyDictionary<string, string>? Properties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BlockPublicAccessConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BlockPublicSecurityGroupRules.ValueEquals(other.BlockPublicSecurityGroupRules)
            && PermittedPublicSecurityGroupRuleRanges.ValueEquals(other.PermittedPublicSecurityGroupRuleRanges)
            && Classification.ValueEquals(other.Classification)
            && Configurations.ValueEquals(other.Configurations)
            && Properties.ValueEquals(other.Properties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BlockPublicSecurityGroupRules);
        hash.AddValue(PermittedPublicSecurityGroupRuleRanges);
        hash.AddValue(Classification);
        hash.AddValue(Configurations);
        hash.AddValue(Properties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
