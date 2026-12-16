using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AmazonEmr.Core;
using AmazonEmr.Core.Exceptions;
using AmazonEmr.Core.Models;
using AmazonEmr.Core.Request;
using AmazonEmr.Core.Response;
using AmazonEmr.Errors;
using AmazonEmr.Models;
using AmazonEmr.Requests.Applications;

namespace AmazonEmr.Api;

public sealed class Applications
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Applications(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Create Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreateApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an application.
    /// </remarks>
    public Task<CreateApplicationResponse> CreateApplication(CreateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateApplicationResponse>(),
            CreateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="CreateApplicationResponse"/> of <see cref="CreateApplicationError"/> instance.</returns>
    /// <remarks>
    /// Creates an application.
    /// </remarks>
    public Task<ApiResult<CreateApplicationResponse, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreateApplicationResponse>(),
            CreateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Deletes an application. An application has to be in a stopped or created state in order to be deleted.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteApplication(DeleteApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> of <see cref="DeleteApplicationError"/> instance.</returns>
    /// <remarks>
    /// Deletes an application. An application has to be in a stopped or created state in order to be deleted.
    /// </remarks>
    public Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Displays detailed information about a specified application.
    /// </remarks>
    public Task<GetApplicationResponse> GetApplication(GetApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetApplicationResponse>(),
            GetApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetApplicationResponse"/> of <see cref="GetApplicationError"/> instance.</returns>
    /// <remarks>
    /// Displays detailed information about a specified application.
    /// </remarks>
    public Task<ApiResult<GetApplicationResponse, GetApplicationError>> GetApplicationAsResult(GetApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetApplicationResponse>(),
            GetApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListApplicationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListApplicationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists applications based on a set of parameters.
    /// </remarks>
    public Task<ListApplicationsResponse> ListApplications(ListApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("states", request.States),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationsResponse>(),
            ListApplicationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List Applications
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="ListApplicationsResponse"/> of <see cref="ListApplicationsError"/> instance.</returns>
    /// <remarks>
    /// Lists applications based on a set of parameters.
    /// </remarks>
    public Task<ApiResult<ListApplicationsResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications"),
            [],
            [
                new Param("nextToken", request.NextToken),
                new Param("maxResults", request.MaxResults),
                new Param("states", request.States),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ListApplicationsResponse>(),
            ListApplicationsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UpdateApplicationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateApplicationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a specified application. An application has to be in a stopped or created state in order to be updated.
    /// </remarks>
    public Task<UpdateApplicationResponse> UpdateApplication(UpdateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateApplicationResponse>(),
            UpdateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Application
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="UpdateApplicationResponse"/> of <see cref="UpdateApplicationError"/> instance.</returns>
    /// <remarks>
    /// Updates a specified application. An application has to be in a stopped or created state in order to be updated.
    /// </remarks>
    public Task<ApiResult<UpdateApplicationResponse, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/applications/{applicationId}"),
            [new TemplateParam("applicationId", request.ApplicationId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UpdateApplicationResponse>(),
            UpdateApplicationError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
