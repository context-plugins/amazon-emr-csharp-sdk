using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record SparkSqlJobDriver
{
    /// <summary>
    /// The SQL file to be executed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entryPoint")]
    public string? EntryPoint { get; init; }

    /// <summary>
    /// The Spark parameters to be included in the Spark SQL command.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sparkSqlParameters")]
    public string? SparkSqlParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
