using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;

namespace AmazonEmr.Models;

public record JobTemplateData
{
    /// <summary>
    /// The execution role ARN of the job run.
    /// </summary>
    [JsonPropertyName("executionRoleArn")]
    public required string ExecutionRoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The release version of Amazon EMR.
    /// </summary>
    [JsonPropertyName("releaseLabel")]
    public required string ReleaseLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationOverrides")]
    public ParametricConfigurationOverrides? ConfigurationOverrides { get; init; }

    [JsonPropertyName("jobDriver")]
    public required JobDriver JobDriver
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The configuration of parameters existing in the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterConfiguration")]
    public IReadOnlyDictionary<string, TemplateParameterConfiguration>? ParameterConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The tags assigned to jobs started using the job template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTags")]
    public IReadOnlyDictionary<string, string>? JobTags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobTemplateData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecutionRoleArn.ValueEquals(other.ExecutionRoleArn)
            && ReleaseLabel.ValueEquals(other.ReleaseLabel)
            && ConfigurationOverrides.ValueEquals(other.ConfigurationOverrides)
            && JobDriver.ValueEquals(other.JobDriver)
            && ParameterConfiguration.ValueEquals(other.ParameterConfiguration)
            && JobTags.ValueEquals(other.JobTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExecutionRoleArn);
        hash.AddValue(ReleaseLabel);
        hash.AddValue(ConfigurationOverrides);
        hash.AddValue(JobDriver);
        hash.AddValue(ParameterConfiguration);
        hash.AddValue(JobTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
