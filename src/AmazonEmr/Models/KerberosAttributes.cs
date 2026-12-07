using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record KerberosAttributes
{
    /// <summary>
    /// The name of the Kerberos realm to which all nodes in a cluster belong. For example, EC2.INTERNAL.
    /// </summary>
    [JsonPropertyName("Realm")]
    public required string Realm
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The password used within the cluster for the kadmin service on the cluster-dedicated KDC, which maintains Kerberos principals, password policies, and keytabs for the cluster.
    /// </summary>
    [JsonPropertyName("KdcAdminPassword")]
    public required string KdcAdminPassword
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Required only when establishing a cross-realm trust with a KDC in a different realm. The cross-realm principal password, which must be identical across realms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrossRealmTrustPrincipalPassword")]
    public string? CrossRealmTrustPrincipalPassword { get; init; }

    /// <summary>
    /// Required only when establishing a cross-realm trust with an Active Directory domain. A user with sufficient privileges to join resources to the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ADDomainJoinUser")]
    public string? AdDomainJoinUser { get; init; }

    /// <summary>
    /// The Active Directory password for ADDomainJoinUser.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ADDomainJoinPassword")]
    public string? AdDomainJoinPassword { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
