using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record ShrinkPolicy
{
    /// <summary>
    /// The desired timeout for decommissioning an instance. Overrides the default YARN decommissioning timeout.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DecommissionTimeout")]
    public int? DecommissionTimeout { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceResizePolicy")]
    public InstanceResizePolicy? InstanceResizePolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
