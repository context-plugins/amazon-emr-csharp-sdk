using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record EbsBlockDeviceConfig
{
    [JsonPropertyName("VolumeSpecification")]
    public required VolumeSpecification VolumeSpecification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of EBS volumes with a specific volume configuration that are associated with every instance in the instance group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumesPerInstance")]
    public int? VolumesPerInstance { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
