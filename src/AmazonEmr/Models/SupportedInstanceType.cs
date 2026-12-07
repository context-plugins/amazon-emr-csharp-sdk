using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SupportedInstanceType
{
    /// <summary>
    /// The Amazon EC2 instance type, for example m5.xlarge, of the SupportedInstanceType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The amount of memory that is available to Amazon EMR from the SupportedInstanceType. The kernel and hypervisor software consume some memory, so this value might be lower than the overall memory for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryGB")]
    public double? MemoryGb { get; init; }

    /// <summary>
    /// StorageGB represents the storage capacity of the SupportedInstanceType. This value is 0 for Amazon EBS-only instance types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageGB")]
    public int? StorageGb { get; init; }

    /// <summary>
    /// The number of vCPUs available for the SupportedInstanceType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VCPU")]
    public int? Vcpu { get; init; }

    /// <summary>
    /// Indicates whether the SupportedInstanceType only supports 64-bit architecture.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Is64BitsOnly")]
    public bool? Is64BitsOnly { get; init; }

    /// <summary>
    /// The Amazon EC2 family and generation for the SupportedInstanceType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFamilyId")]
    public string? InstanceFamilyId { get; init; }

    /// <summary>
    /// Indicates whether the SupportedInstanceType supports Amazon EBS optimization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimizedAvailable")]
    public bool? EbsOptimizedAvailable { get; init; }

    /// <summary>
    /// Indicates whether the SupportedInstanceType uses Amazon EBS optimization by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimizedByDefault")]
    public bool? EbsOptimizedByDefault { get; init; }

    /// <summary>
    /// Number of disks for the SupportedInstanceType. This value is 0 for Amazon EBS-only instance types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfDisks")]
    public int? NumberOfDisks { get; init; }

    /// <summary>
    /// Indicates whether the SupportedInstanceType only supports Amazon EBS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsStorageOnly")]
    public bool? EbsStorageOnly { get; init; }

    /// <summary>
    /// The CPU architecture, for example X86_64 or AARCH64.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Architecture")]
    public string? Architecture { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
