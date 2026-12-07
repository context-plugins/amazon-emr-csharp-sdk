namespace AmazonEmr.Requests.Operations;

/// <summary>
/// The inputs of the GetResourceDashboard operation.
/// </summary>
public sealed record GetResourceDashboardRequest
{
    /// <summary>
    /// The ID of the application that the resource belongs to.
    /// </summary>
    public required string ApplicationId { get; init; }

    /// <summary>
    /// The ID of the resource.
    /// </summary>
    public required string ResourceId { get; init; }

    /// <summary>
    /// The type of resource to access the dashboard for. Currently, only Session is supported.
    /// </summary>
    public required string ResourceType { get; init; }

    /// <summary>
    /// Allows access to system profile logs for Lake Formation-enabled sessions. Default is false.
    /// </summary>
    public bool? AccessSystemProfileLogs { get; init; }
}
