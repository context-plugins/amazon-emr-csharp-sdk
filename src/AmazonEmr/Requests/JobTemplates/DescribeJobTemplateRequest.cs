namespace AmazonEmr.Requests.JobTemplates;

/// <summary>
/// The inputs of the DescribeJobTemplate operation.
/// </summary>
public sealed record DescribeJobTemplateRequest
{
    /// <summary>
    /// The ID of the job template that will be described.
    /// </summary>
    public required string Id { get; init; }
}
