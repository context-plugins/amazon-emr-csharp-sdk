using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonEmr.Core;
using AmazonEmr.Core.Exceptions;
using AmazonEmr.Core.Extensions;
using AmazonEmr.Core.Models;
using AmazonEmr.Core.Request;
using AmazonEmr.Core.Response;
using AmazonEmr.Errors;
using AmazonEmr.Models;
using AmazonEmr.Requests.Jobruns;

namespace AmazonEmr.Api;

public sealed class Jobruns
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Jobruns(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cancel Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CancelJobRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelJobRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a job run. A job run is a unit of work, such as a Spark jar, PySpark script, or SparkSQL query, that you submit to Amazon EMR on EKS.
    /// </remarks>
    public Task<CancelJobRunResponse> CancelJobRun(CancelJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/jobruns/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<CancelJobRunResponse>(),
            CancelJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Cancel Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EmrServerlessCancelJobRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CancelJobRunAmazonEmrJobrunsApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Cancels a job run.
    /// </remarks>
    public Task<EmrServerlessCancelJobRunResponse> CancelJobRunAmazonEmrJobrunsApi(CancelJobRunAmazonEmrJobrunsApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/jobruns/{jobRunId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("jobRunId", request.JobRunId),
            ],
            [new Param("shutdownGracePeriodInSeconds", request.ShutdownGracePeriodInSeconds)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<EmrServerlessCancelJobRunResponse>(),
            CancelJobRunAmazonEmrJobrunsApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeJobRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeJobRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays detailed information about a job run. A job run is a unit of work, such as a Spark jar, PySpark script, or SparkSQL query, that you submit to Amazon EMR on EKS.
    /// </remarks>
    public Task<DescribeJobRunResponse> DescribeJobRun(DescribeJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/jobruns/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeJobRunResponse>(),
            DescribeJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetJobRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetJobRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays detailed information about a job run.
    /// </remarks>
    public Task<GetJobRunResponse> GetJobRun(GetJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/jobruns/{jobRunId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("jobRunId", request.JobRunId),
            ],
            [new Param("attempt", request.Attempt)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetJobRunResponse>(),
            GetJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListJobRunsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobRunsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists job runs based on a set of parameters. A job run is a unit of work, such as a Spark jar, PySpark script, or SparkSQL query, that you submit to Amazon EMR on EKS.
    /// </remarks>
    public Task<ListJobRunsResponse> ListJobRuns(ListJobRunsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/jobruns"),
            [new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [
                new Param("createdBefore", request.CreatedBefore?.ToIso8601()),
                new Param("createdAfter", request.CreatedAfter?.ToIso8601()),
                new Param("name", request.Name),
                new Param("states", request.States),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListJobRunsResponse>(),
            ListJobRunsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Job Runs
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EmrServerlessListJobRunsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListJobRunsAmazonEmrJobrunsApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists job runs based on a set of parameters.
    /// </remarks>
    public Task<EmrServerlessListJobRunsResponse> ListJobRunsAmazonEmrJobrunsApi(ListJobRunsAmazonEmrJobrunsApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/jobruns"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("createdAtAfter", request.CreatedAtAfter?.ToIso8601()),
                new Param("createdAtBefore", request.CreatedAtBefore?.ToIso8601()),
                new Param("states", request.States),
                new Param("mode", request.Mode),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EmrServerlessListJobRunsResponse>(),
            ListJobRunsAmazonEmrJobrunsApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartJobRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartJobRunError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a job run. A job run is a unit of work, such as a Spark jar, PySpark script, or SparkSQL query, that you submit to Amazon EMR on EKS.
    /// </remarks>
    public Task<StartJobRunResponse> StartJobRun(StartJobRunRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/jobruns"),
            [new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartJobRunResponse>(),
            StartJobRunError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Job Run
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EmrServerlessStartJobRunResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartJobRunAmazonEmrJobrunsApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Starts a job run.
    /// </remarks>
    public Task<EmrServerlessStartJobRunResponse> StartJobRunAmazonEmrJobrunsApi(StartJobRunAmazonEmrJobrunsApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/jobruns"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EmrServerlessStartJobRunResponse>(),
            StartJobRunAmazonEmrJobrunsApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
