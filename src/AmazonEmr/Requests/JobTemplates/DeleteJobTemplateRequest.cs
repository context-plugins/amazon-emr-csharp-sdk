namespace AmazonEmr.Requests.JobTemplates;

/// <summary>
/// The inputs of the DeleteJobTemplate operation.
/// </summary>
public sealed record DeleteJobTemplateRequest
{
    /// <summary>
    /// The ID of the job template that will be deleted.
    /// </summary>
    public required string Id { get; init; }
}
