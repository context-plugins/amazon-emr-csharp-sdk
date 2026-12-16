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
using AmazonEmr.Requests.SessionApi;

namespace AmazonEmr.Api;

public sealed class SessionApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SessionApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about a session.
    /// </remarks>
    public Task GetSession(GetSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrAutoTerminationPolicyApi("/#GetSession"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="GetSessionError"/> instance.</returns>
    /// <remarks>
    /// Returns detailed information about a session.
    /// </remarks>
    public Task<ApiResult<VoidResponse, GetSessionError>> GetSessionAsResult(GetSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonEmrAutoTerminationPolicyApi("/#GetSession"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSessionAmazonEmrSessionApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays detailed information about a session.
    /// </remarks>
    public Task<GetSessionResponse> GetSessionAmazonEmrSessionApi(GetSessionAmazonEmrSessionApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/sessions/{sessionId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("sessionId", request.SessionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSessionResponse>(),
            GetSessionAmazonEmrSessionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetSessionResponse"/> of <see cref="GetSessionAmazonEmrSessionApiError"/> instance.</returns>
    /// <remarks>
    /// Displays detailed information about a session.
    /// </remarks>
    public Task<ApiResult<GetSessionResponse, GetSessionAmazonEmrSessionApiError>> GetSessionAmazonEmrSessionApiAsResult(GetSessionAmazonEmrSessionApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/sessions/{sessionId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("sessionId", request.SessionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSessionResponse>(),
            GetSessionAmazonEmrSessionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sessions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSessionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the sessions on a cluster. You can filter the results by session state. Newer sessions are returned first.
    /// </remarks>
    public Task ListSessions(ListSessionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrAutoTerminationPolicyApi("/#ListSessions"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ListSessionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sessions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="ListSessionsError"/> instance.</returns>
    /// <remarks>
    /// Lists the sessions on a cluster. You can filter the results by session state. Newer sessions are returned first.
    /// </remarks>
    public Task<ApiResult<VoidResponse, ListSessionsError>> ListSessionsAsResult(ListSessionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonEmrAutoTerminationPolicyApi("/#ListSessions"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ListSessionsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sessions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListSessionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListSessionsAmazonEmrSessionApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists sessions for the specified application. You can filter sessions by state and creation time.
    /// </remarks>
    public Task<ListSessionsResponse> ListSessionsAmazonEmrSessionApi(ListSessionsAmazonEmrSessionApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/sessions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("states", request.States),
                new Param("createdAtAfter", request.CreatedAtAfter?.ToIso8601()),
                new Param("createdAtBefore", request.CreatedAtBefore?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSessionsResponse>(),
            ListSessionsAmazonEmrSessionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Sessions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListSessionsResponse"/> of <see cref="ListSessionsAmazonEmrSessionApiError"/> instance.</returns>
    /// <remarks>
    /// Lists sessions for the specified application. You can filter sessions by state and creation time.
    /// </remarks>
    public Task<ApiResult<ListSessionsResponse, ListSessionsAmazonEmrSessionApiError>> ListSessionsAmazonEmrSessionApiAsResult(ListSessionsAmazonEmrSessionApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/sessions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("states", request.States),
                new Param("createdAtAfter", request.CreatedAtAfter?.ToIso8601()),
                new Param("createdAtBefore", request.CreatedAtBefore?.ToIso8601()),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListSessionsResponse>(),
            ListSessionsAmazonEmrSessionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartSessionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates and starts a new Spark Connect session on the specified cluster. The cluster must be in the RUNNING or WAITING state and have sessions enabled. This operation is supported in Amazon EMR Spark 8.0.0 and later.
    /// </remarks>
    public Task StartSession(StartSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAmazonEmrAutoTerminationPolicyApi("/#StartSession"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            StartSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="StartSessionError"/> instance.</returns>
    /// <remarks>
    /// Creates and starts a new Spark Connect session on the specified cluster. The cluster must be in the RUNNING or WAITING state and have sessions enabled. This operation is supported in Amazon EMR Spark 8.0.0 and later.
    /// </remarks>
    public Task<ApiResult<VoidResponse, StartSessionError>> StartSessionAsResult(StartSessionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.DefaultAmazonEmrAutoTerminationPolicyApi("/#StartSession"),
            [],
            [],
            [new HeaderParam("X-Amz-Target", request.XAmzTarget), new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            StartSessionError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StartSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="StartSessionAmazonEmrSessionApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates and starts a new session on the specified application. The application must be in the STARTED state or have AutoStart enabled, and have interactive sessions enabled. This operation is supported for EMR release 7.13.0 and later.
    /// </remarks>
    public Task<StartSessionResponse> StartSessionAmazonEmrSessionApi(StartSessionAmazonEmrSessionApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/sessions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartSessionResponse>(),
            StartSessionAmazonEmrSessionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="StartSessionResponse"/> of <see cref="StartSessionAmazonEmrSessionApiError"/> instance.</returns>
    /// <remarks>
    /// Creates and starts a new session on the specified application. The application must be in the STARTED state or have AutoStart enabled, and have interactive sessions enabled. This operation is supported for EMR release 7.13.0 and later.
    /// </remarks>
    public Task<ApiResult<StartSessionResponse, StartSessionAmazonEmrSessionApiError>> StartSessionAmazonEmrSessionApiAsResult(StartSessionAmazonEmrSessionApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/sessions"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<StartSessionResponse>(),
            StartSessionAmazonEmrSessionApiError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Terminate Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TerminateSessionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TerminateSession2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Terminates the specified session. After you terminate a session, it enters the TERMINATING state and then the TERMINATED state. You can still access the Spark History Server for a terminated session through the GetResourceDashboard operation.
    /// </remarks>
    public Task<TerminateSessionResponse> TerminateSession2(TerminateSession2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}/sessions/{sessionId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("sessionId", request.SessionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<TerminateSessionResponse>(),
            TerminateSession2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Terminate Session
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TerminateSessionResponse"/> of <see cref="TerminateSession2Error"/> instance.</returns>
    /// <remarks>
    /// Terminates the specified session. After you terminate a session, it enters the TERMINATING state and then the TERMINATED state. You can still access the Spark History Server for a terminated session through the GetResourceDashboard operation.
    /// </remarks>
    public Task<ApiResult<TerminateSessionResponse, TerminateSession2Error>> TerminateSession2AsResult(TerminateSession2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}/sessions/{sessionId}"),
            [
                new TemplateParam("applicationId", request.ApplicationId),
                new TemplateParam("sessionId", request.SessionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<TerminateSessionResponse>(),
            TerminateSession2Error.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
