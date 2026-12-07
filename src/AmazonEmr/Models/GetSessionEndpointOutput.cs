using System;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record GetSessionEndpointOutput
{
    /// <summary>
    /// The Spark Connect endpoint URL to use in the PySpark client.
    /// </summary>
    [JsonPropertyName("Endpoint")]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A time-limited authentication token used to connect to the Spark Connect endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthToken")]
    public string? AuthToken { get; init; }

    /// <summary>
    /// The time at which the authentication token expires. After this time, call GetSessionEndpoint again to obtain a new token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthTokenExpirationTime")]
    public DateTimeOffset? AuthTokenExpirationTime { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Credentials")]
    public Credentials? Credentials { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
