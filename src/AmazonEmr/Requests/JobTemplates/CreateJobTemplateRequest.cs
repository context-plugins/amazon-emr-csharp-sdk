using AmazonEmr.Models;

namespace AmazonEmr.Requests.JobTemplates;

/// <summary>
/// The inputs of the CreateJobTemplate operation.
/// </summary>
public sealed record CreateJobTemplateRequest
{
    public JobtemplatesRequest? Body { get; init; }
}
