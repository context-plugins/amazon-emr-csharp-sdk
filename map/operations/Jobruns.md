<!-- Generated file — do not edit; regenerated with the SDK. -->

# Jobruns — operations

Accessor: `client.Jobruns` · Source: `src/AmazonEmr/Api/Jobruns.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelJobRun

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelJobRun(CancelJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `VirtualClusterId`
- **Returns**: `CancelJobRunResponse`
- **Result**: `Task<ApiResult<CancelJobRunResponse, CancelJobRunError>> CancelJobRunAsResult(CancelJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelJobRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelJobRunRequest` | `src/AmazonEmr/Requests/Jobruns/CancelJobRunRequest.cs` |
| `CancelJobRunResponse` | `src/AmazonEmr/Models/CancelJobRunResponse.cs` |
| `CancelJobRunError` | `src/AmazonEmr/Errors/CancelJobRunError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### CancelJobRunAmazonEmrJobrunsApi

- **Auth**: `options.Sigv4`
- **Signature**: `CancelJobRunAmazonEmrJobrunsApi(CancelJobRunAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `JobRunId`
- **Query params (wire ← C#)**: `shutdownGracePeriodInSeconds` ← `ShutdownGracePeriodInSeconds`
- **Returns**: `EmrServerlessCancelJobRunResponse`
- **Result**: `Task<ApiResult<EmrServerlessCancelJobRunResponse, CancelJobRunAmazonEmrJobrunsApiError>> CancelJobRunAmazonEmrJobrunsApiAsResult(CancelJobRunAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelJobRunAmazonEmrJobrunsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelJobRunAmazonEmrJobrunsApiRequest` | `src/AmazonEmr/Requests/Jobruns/CancelJobRunAmazonEmrJobrunsApiRequest.cs` |
| `EmrServerlessCancelJobRunResponse` | `src/AmazonEmr/Models/EmrServerlessCancelJobRunResponse.cs` |
| `CancelJobRunAmazonEmrJobrunsApiError` | `src/AmazonEmr/Errors/CancelJobRunAmazonEmrJobrunsApiError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### DescribeJobRun

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJobRun(DescribeJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `VirtualClusterId`
- **Returns**: `DescribeJobRunResponse`
- **Result**: `Task<ApiResult<DescribeJobRunResponse, DescribeJobRunError>> DescribeJobRunAsResult(DescribeJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobRunRequest` | `src/AmazonEmr/Requests/Jobruns/DescribeJobRunRequest.cs` |
| `DescribeJobRunResponse` | `src/AmazonEmr/Models/DescribeJobRunResponse.cs` |
| `DescribeJobRunError` | `src/AmazonEmr/Errors/DescribeJobRunError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### GetJobRun

- **Auth**: `options.Sigv4`
- **Signature**: `GetJobRun(GetJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `JobRunId`
- **Query params (wire ← C#)**: `attempt` ← `Attempt`
- **Returns**: `GetJobRunResponse`
- **Result**: `Task<ApiResult<GetJobRunResponse, GetJobRunError>> GetJobRunAsResult(GetJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetJobRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobRunRequest` | `src/AmazonEmr/Requests/Jobruns/GetJobRunRequest.cs` |
| `GetJobRunResponse` | `src/AmazonEmr/Models/GetJobRunResponse.cs` |
| `GetJobRunError` | `src/AmazonEmr/Errors/GetJobRunError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### ListJobRuns

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListJobRuns(ListJobRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VirtualClusterId`
- **Query params (wire ← C#)**: `createdBefore` ← `CreatedBefore`, `createdAfter` ← `CreatedAfter`, `name` ← `Name`, `states` ← `States`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListJobRunsResponse`
- **Result**: `Task<ApiResult<ListJobRunsResponse, ListJobRunsError>> ListJobRunsAsResult(ListJobRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobRunsRequest` | `src/AmazonEmr/Requests/Jobruns/ListJobRunsRequest.cs` |
| `StateListJobRuns` | `src/AmazonEmr/Models/Enums/StateListJobRuns.cs` |
| `ListJobRunsResponse` | `src/AmazonEmr/Models/ListJobRunsResponse.cs` |
| `ListJobRunsError` | `src/AmazonEmr/Errors/ListJobRunsError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### ListJobRunsAmazonEmrJobrunsApi

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobRunsAmazonEmrJobrunsApi(ListJobRunsAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `createdAtAfter` ← `CreatedAtAfter`, `createdAtBefore` ← `CreatedAtBefore`, `states` ← `States`, `mode` ← `Mode`
- **Returns**: `EmrServerlessListJobRunsResponse`
- **Result**: `Task<ApiResult<EmrServerlessListJobRunsResponse, ListJobRunsAmazonEmrJobrunsApiError>> ListJobRunsAmazonEmrJobrunsApiAsResult(ListJobRunsAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobRunsAmazonEmrJobrunsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobRunsAmazonEmrJobrunsApiRequest` | `src/AmazonEmr/Requests/Jobruns/ListJobRunsAmazonEmrJobrunsApiRequest.cs` |
| `EmrServerlessListJobRunsResponse` | `src/AmazonEmr/Models/EmrServerlessListJobRunsResponse.cs` |
| `ListJobRunsAmazonEmrJobrunsApiError` | `src/AmazonEmr/Errors/ListJobRunsAmazonEmrJobrunsApiError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### StartJobRun

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartJobRun(StartJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VirtualClusterId`
- **Returns**: `StartJobRunResponse`
- **Result**: `Task<ApiResult<StartJobRunResponse, StartJobRunError>> StartJobRunAsResult(StartJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartJobRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartJobRunRequest` | `src/AmazonEmr/Requests/Jobruns/StartJobRunRequest.cs` |
| `VirtualclustersJobrunsRequest` | `src/AmazonEmr/Models/VirtualclustersJobrunsRequest.cs` |
| `StartJobRunResponse` | `src/AmazonEmr/Models/StartJobRunResponse.cs` |
| `StartJobRunError` | `src/AmazonEmr/Errors/StartJobRunError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### StartJobRunAmazonEmrJobrunsApi

- **Auth**: `options.Sigv4`
- **Signature**: `StartJobRunAmazonEmrJobrunsApi(StartJobRunAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `EmrServerlessStartJobRunResponse`
- **Result**: `Task<ApiResult<EmrServerlessStartJobRunResponse, StartJobRunAmazonEmrJobrunsApiError>> StartJobRunAmazonEmrJobrunsApiAsResult(StartJobRunAmazonEmrJobrunsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartJobRunAmazonEmrJobrunsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartJobRunAmazonEmrJobrunsApiRequest` | `src/AmazonEmr/Requests/Jobruns/StartJobRunAmazonEmrJobrunsApiRequest.cs` |
| `ApplicationsJobrunsRequest` | `src/AmazonEmr/Models/ApplicationsJobrunsRequest.cs` |
| `EmrServerlessStartJobRunResponse` | `src/AmazonEmr/Models/EmrServerlessStartJobRunResponse.cs` |
| `StartJobRunAmazonEmrJobrunsApiError` | `src/AmazonEmr/Errors/StartJobRunAmazonEmrJobrunsApiError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonEmr/Models/ConflictException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

