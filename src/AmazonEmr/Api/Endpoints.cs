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
using AmazonEmr.Requests.Endpoints;

namespace AmazonEmr.Api;

public sealed class Endpoints
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Endpoints(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Managed Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateManagedEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateManagedEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates a managed endpoint. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.
    /// </remarks>
    public Task<CreateManagedEndpointResponse> CreateManagedEndpoint(CreateManagedEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/endpoints"),
            [new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateManagedEndpointResponse>(),
            CreateManagedEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Managed Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateManagedEndpointResponse"/> of <see cref="CreateManagedEndpointError"/> instance.</returns>
    /// <remarks>
    /// Creates a managed endpoint. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.
    /// </remarks>
    public Task<ApiResult<CreateManagedEndpointResponse, CreateManagedEndpointError>> CreateManagedEndpointAsResult(CreateManagedEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/endpoints"),
            [new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateManagedEndpointResponse>(),
            CreateManagedEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Managed Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DeleteManagedEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteManagedEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes a managed endpoint. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.
    /// </remarks>
    public Task<DeleteManagedEndpointResponse> DeleteManagedEndpoint(DeleteManagedEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/endpoints/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteManagedEndpointResponse>(),
            DeleteManagedEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Managed Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DeleteManagedEndpointResponse"/> of <see cref="DeleteManagedEndpointError"/> instance.</returns>
    /// <remarks>
    /// Deletes a managed endpoint. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.
    /// </remarks>
    public Task<ApiResult<DeleteManagedEndpointResponse, DeleteManagedEndpointError>> DeleteManagedEndpointAsResult(DeleteManagedEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/endpoints/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<DeleteManagedEndpointResponse>(),
            DeleteManagedEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Managed Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DescribeManagedEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeManagedEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays detailed information about a managed endpoint. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.
    /// </remarks>
    public Task<DescribeManagedEndpointResponse> DescribeManagedEndpoint(DescribeManagedEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/endpoints/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeManagedEndpointResponse>(),
            DescribeManagedEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Describe Managed Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DescribeManagedEndpointResponse"/> of <see cref="DescribeManagedEndpointError"/> instance.</returns>
    /// <remarks>
    /// Displays detailed information about a managed endpoint. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.
    /// </remarks>
    public Task<ApiResult<DescribeManagedEndpointResponse, DescribeManagedEndpointError>> DescribeManagedEndpointAsResult(DescribeManagedEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/endpoints/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DescribeManagedEndpointResponse>(),
            DescribeManagedEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Session Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSessionEndpointResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSessionEndpointError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the session endpoint URL and a time-limited authentication token for the specified session. Use the endpoint and token to connect a client to the session. Call this operation again when the authentication token expires to obtain a new token.
    /// </remarks>
    public Task<GetSessionEndpointResponse> GetSessionEndpoint(GetSessionEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/sessions/{sessionId}/endpoint"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("sessionId", request.SessionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSessionEndpointResponse>(),
            GetSessionEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Session Endpoint
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSessionEndpointResponse"/> of <see cref="GetSessionEndpointError"/> instance.</returns>
    /// <remarks>
    /// Returns the session endpoint URL and a time-limited authentication token for the specified session. Use the endpoint and token to connect a client to the session. Call this operation again when the authentication token expires to obtain a new token.
    /// </remarks>
    public Task<ApiResult<GetSessionEndpointResponse, GetSessionEndpointError>> GetSessionEndpointAsResult(GetSessionEndpointRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/sessions/{sessionId}/endpoint"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("sessionId", request.SessionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSessionEndpointResponse>(),
            GetSessionEndpointError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Managed Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListManagedEndpointsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListManagedEndpointsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists managed endpoints based on a set of parameters. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.
    /// </remarks>
    public Task<ListManagedEndpointsResponse> ListManagedEndpoints(ListManagedEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/endpoints"),
            [new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [
                new Param("createdBefore", request.CreatedBefore?.ToIso8601()),
                new Param("createdAfter", request.CreatedAfter?.ToIso8601()),
                new Param("types", request.Types),
                new Param("states", request.States),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListManagedEndpointsResponse>(),
            ListManagedEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Managed Endpoints
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListManagedEndpointsResponse"/> of <see cref="ListManagedEndpointsError"/> instance.</returns>
    /// <remarks>
    /// Lists managed endpoints based on a set of parameters. A managed endpoint is a gateway that connects Amazon EMR Studio to Amazon EMR on EKS so that Amazon EMR Studio can communicate with your virtual cluster.
    /// </remarks>
    public Task<ApiResult<ListManagedEndpointsResponse, ListManagedEndpointsError>> ListManagedEndpointsAsResult(ListManagedEndpointsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonEmrEndpointsApi("/virtualclusters/{virtualClusterId}/endpoints"),
            [new TemplateParam("virtualClusterId", request.VirtualClusterId)],
            [
                new Param("createdBefore", request.CreatedBefore?.ToIso8601()),
                new Param("createdAfter", request.CreatedAfter?.ToIso8601()),
                new Param("types", request.Types),
                new Param("states", request.States),
                new Param("maxResults", request.MaxResults),
                new Param("nextToken", request.NextToken),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListManagedEndpointsResponse>(),
            ListManagedEndpointsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
