<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonEmr/Api/Operations.cs` · 33 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddJobFlowSteps

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddJobFlowSteps(AddJobFlowStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddJobFlowStepsError>> AddJobFlowStepsAsResult(AddJobFlowStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddJobFlowStepsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddJobFlowStepsRequest` | `src/AmazonEmr/Requests/Operations/AddJobFlowStepsRequest.cs` |
| `XAmzTargetAddJobFlowSteps` | `src/AmazonEmr/Models/Enums/XAmzTargetAddJobFlowSteps.cs` |
| `AddJobFlowStepsError` | `src/AmazonEmr/Errors/AddJobFlowStepsError.cs` |

### AddTags

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddTags(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddTagsError>> AddTagsAsResult(AddTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsRequest` | `src/AmazonEmr/Requests/Operations/AddTagsRequest.cs` |
| `XAmzTargetAddTags` | `src/AmazonEmr/Models/Enums/XAmzTargetAddTags.cs` |
| `AddTagsError` | `src/AmazonEmr/Errors/AddTagsError.cs` |

### CreatePersistentAppUi

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreatePersistentAppUi(CreatePersistentAppUiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePersistentAppUiError>> CreatePersistentAppUiAsResult(CreatePersistentAppUiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePersistentAppUiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePersistentAppUiRequest` | `src/AmazonEmr/Requests/Operations/CreatePersistentAppUiRequest.cs` |
| `XAmzTargetCreatePersistentAppUi` | `src/AmazonEmr/Models/Enums/XAmzTargetCreatePersistentAppUi.cs` |
| `CreatePersistentAppUiError` | `src/AmazonEmr/Errors/CreatePersistentAppUiError.cs` |

### DescribeJobFlows

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJobFlows(DescribeJobFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeJobFlowsError>> DescribeJobFlowsAsResult(DescribeJobFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobFlowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobFlowsRequest` | `src/AmazonEmr/Requests/Operations/DescribeJobFlowsRequest.cs` |
| `XAmzTargetDescribeJobFlows` | `src/AmazonEmr/Models/Enums/XAmzTargetDescribeJobFlows.cs` |
| `DescribeJobFlowsError` | `src/AmazonEmr/Errors/DescribeJobFlowsError.cs` |

### DescribePersistentAppUi

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribePersistentAppUi(DescribePersistentAppUiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribePersistentAppUiError>> DescribePersistentAppUiAsResult(DescribePersistentAppUiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribePersistentAppUiError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePersistentAppUiRequest` | `src/AmazonEmr/Requests/Operations/DescribePersistentAppUiRequest.cs` |
| `XAmzTargetDescribePersistentAppUi` | `src/AmazonEmr/Models/Enums/XAmzTargetDescribePersistentAppUi.cs` |
| `DescribePersistentAppUiError` | `src/AmazonEmr/Errors/DescribePersistentAppUiError.cs` |

### DescribeReleaseLabel

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReleaseLabel(DescribeReleaseLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReleaseLabelError>> DescribeReleaseLabelAsResult(DescribeReleaseLabelRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReleaseLabelError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReleaseLabelRequest` | `src/AmazonEmr/Requests/Operations/DescribeReleaseLabelRequest.cs` |
| `XAmzTargetDescribeReleaseLabel` | `src/AmazonEmr/Models/Enums/XAmzTargetDescribeReleaseLabel.cs` |
| `DescribeReleaseLabelError` | `src/AmazonEmr/Errors/DescribeReleaseLabelError.cs` |

### GetBlockPublicAccessConfiguration

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetBlockPublicAccessConfiguration(GetBlockPublicAccessConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetBlockPublicAccessConfigurationError>> GetBlockPublicAccessConfigurationAsResult(GetBlockPublicAccessConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetBlockPublicAccessConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBlockPublicAccessConfigurationRequest` | `src/AmazonEmr/Requests/Operations/GetBlockPublicAccessConfigurationRequest.cs` |
| `XAmzTargetGetBlockPublicAccessConfiguration` | `src/AmazonEmr/Models/Enums/XAmzTargetGetBlockPublicAccessConfiguration.cs` |
| `GetBlockPublicAccessConfigurationError` | `src/AmazonEmr/Errors/GetBlockPublicAccessConfigurationError.cs` |

### GetClusterSessionCredentials

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetClusterSessionCredentials(GetClusterSessionCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetClusterSessionCredentialsError>> GetClusterSessionCredentialsAsResult(GetClusterSessionCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetClusterSessionCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetClusterSessionCredentialsRequest` | `src/AmazonEmr/Requests/Operations/GetClusterSessionCredentialsRequest.cs` |
| `XAmzTargetGetClusterSessionCredentials` | `src/AmazonEmr/Models/Enums/XAmzTargetGetClusterSessionCredentials.cs` |
| `GetClusterSessionCredentialsError` | `src/AmazonEmr/Errors/GetClusterSessionCredentialsError.cs` |

### GetDashboardForJobRun

- **Auth**: `options.Sigv4`
- **Signature**: `GetDashboardForJobRun(GetDashboardForJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `JobRunId`
- **Query params (wire ← C#)**: `attempt` ← `Attempt`, `accessSystemProfileLogs` ← `AccessSystemProfileLogs`
- **Returns**: `GetDashboardForJobRunResponse`
- **Result**: `Task<ApiResult<GetDashboardForJobRunResponse, GetDashboardForJobRunError>> GetDashboardForJobRunAsResult(GetDashboardForJobRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDashboardForJobRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDashboardForJobRunRequest` | `src/AmazonEmr/Requests/Operations/GetDashboardForJobRunRequest.cs` |
| `GetDashboardForJobRunResponse` | `src/AmazonEmr/Models/GetDashboardForJobRunResponse.cs` |
| `GetDashboardForJobRunError` | `src/AmazonEmr/Errors/GetDashboardForJobRunError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### GetManagedEndpointSessionCredentials

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetManagedEndpointSessionCredentials(GetManagedEndpointSessionCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EndpointIdentifier`, `VirtualClusterIdentifier`
- **Returns**: `GetManagedEndpointSessionCredentialsResponse`
- **Result**: `Task<ApiResult<GetManagedEndpointSessionCredentialsResponse, GetManagedEndpointSessionCredentialsError>> GetManagedEndpointSessionCredentialsAsResult(GetManagedEndpointSessionCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetManagedEndpointSessionCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetRequestThrottledException([NotNullWhen(true)] out RequestThrottledException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetManagedEndpointSessionCredentialsRequest` | `src/AmazonEmr/Requests/Operations/GetManagedEndpointSessionCredentialsRequest.cs` |
| `VirtualclustersEndpointsCredentialsRequest` | `src/AmazonEmr/Models/VirtualclustersEndpointsCredentialsRequest.cs` |
| `GetManagedEndpointSessionCredentialsResponse` | `src/AmazonEmr/Models/GetManagedEndpointSessionCredentialsResponse.cs` |
| `GetManagedEndpointSessionCredentialsError` | `src/AmazonEmr/Errors/GetManagedEndpointSessionCredentialsError.cs` |
| `RequestThrottledException` | `src/AmazonEmr/Models/RequestThrottledException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### GetOnClusterAppUiPresignedUrl

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetOnClusterAppUiPresignedUrl(GetOnClusterAppUiPresignedUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetOnClusterAppUiPresignedUrlError>> GetOnClusterAppUiPresignedUrlAsResult(GetOnClusterAppUiPresignedUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetOnClusterAppUiPresignedUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetOnClusterAppUiPresignedUrlRequest` | `src/AmazonEmr/Requests/Operations/GetOnClusterAppUiPresignedUrlRequest.cs` |
| `XAmzTargetAmazonEmrOperationsApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrOperationsApi.cs` |
| `GetOnClusterAppUiPresignedUrlError` | `src/AmazonEmr/Errors/GetOnClusterAppUiPresignedUrlError.cs` |

### GetPersistentAppUiPresignedUrl

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetPersistentAppUiPresignedUrl(GetPersistentAppUiPresignedUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPersistentAppUiPresignedUrlError>> GetPersistentAppUiPresignedUrlAsResult(GetPersistentAppUiPresignedUrlRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPersistentAppUiPresignedUrlError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPersistentAppUiPresignedUrlRequest` | `src/AmazonEmr/Requests/Operations/GetPersistentAppUiPresignedUrlRequest.cs` |
| `XAmzTargetGetPersistentAppUiPresignedUrl` | `src/AmazonEmr/Models/Enums/XAmzTargetGetPersistentAppUiPresignedUrl.cs` |
| `GetPersistentAppUiPresignedUrlError` | `src/AmazonEmr/Errors/GetPersistentAppUiPresignedUrlError.cs` |

### GetResourceDashboard

- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceDashboard(GetResourceDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `ResourceId`, `ResourceType`
- **Query params (wire ← C#)**: `resourceId` ← `ResourceId`, `resourceType` ← `ResourceType`, `accessSystemProfileLogs` ← `AccessSystemProfileLogs`
- **Returns**: `GetResourceDashboardResponse`
- **Result**: `Task<ApiResult<GetResourceDashboardResponse, GetResourceDashboardError>> GetResourceDashboardAsResult(GetResourceDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceDashboardRequest` | `src/AmazonEmr/Requests/Operations/GetResourceDashboardRequest.cs` |
| `GetResourceDashboardResponse` | `src/AmazonEmr/Models/GetResourceDashboardResponse.cs` |
| `GetResourceDashboardError` | `src/AmazonEmr/Errors/GetResourceDashboardError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### GetSessionEndpoint2

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSessionEndpoint2(GetSessionEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetSessionEndpoint2Error>> GetSessionEndpoint2AsResult(GetSessionEndpoint2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSessionEndpoint2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionEndpoint2Request` | `src/AmazonEmr/Requests/Operations/GetSessionEndpoint2Request.cs` |
| `XAmzTargetGetSessionEndpoint` | `src/AmazonEmr/Models/Enums/XAmzTargetGetSessionEndpoint.cs` |
| `GetSessionEndpoint2Error` | `src/AmazonEmr/Errors/GetSessionEndpoint2Error.cs` |

### GetSessionEndpointAmazonEmrOperationsApi

- **Auth**: `options.Sigv4`
- **Signature**: `GetSessionEndpointAmazonEmrOperationsApi(GetSessionEndpointAmazonEmrOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `SessionId`
- **Returns**: `GetSessionEndpointResponse`
- **Result**: `Task<ApiResult<GetSessionEndpointResponse, GetSessionEndpointAmazonEmrOperationsApiError>> GetSessionEndpointAmazonEmrOperationsApiAsResult(GetSessionEndpointAmazonEmrOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSessionEndpointAmazonEmrOperationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionEndpointAmazonEmrOperationsApiRequest` | `src/AmazonEmr/Requests/Operations/GetSessionEndpointAmazonEmrOperationsApiRequest.cs` |
| `GetSessionEndpointResponse` | `src/AmazonEmr/Models/GetSessionEndpointResponse.cs` |
| `GetSessionEndpointAmazonEmrOperationsApiError` | `src/AmazonEmr/Errors/GetSessionEndpointAmazonEmrOperationsApiError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### ListBootstrapActions

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListBootstrapActions(ListBootstrapActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListBootstrapActionsError>> ListBootstrapActionsAsResult(ListBootstrapActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListBootstrapActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBootstrapActionsRequest` | `src/AmazonEmr/Requests/Operations/ListBootstrapActionsRequest.cs` |
| `XAmzTargetListBootstrapActions` | `src/AmazonEmr/Models/Enums/XAmzTargetListBootstrapActions.cs` |
| `ListBootstrapActionsError` | `src/AmazonEmr/Errors/ListBootstrapActionsError.cs` |

### ListInstances

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListInstances(ListInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListInstancesError>> ListInstancesAsResult(ListInstancesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstancesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstancesRequest` | `src/AmazonEmr/Requests/Operations/ListInstancesRequest.cs` |
| `XAmzTargetListInstances` | `src/AmazonEmr/Models/Enums/XAmzTargetListInstances.cs` |
| `ListInstancesError` | `src/AmazonEmr/Errors/ListInstancesError.cs` |

### ListJobRunAttempts

- **Auth**: `options.Sigv4`
- **Signature**: `ListJobRunAttempts(ListJobRunAttemptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `JobRunId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`
- **Returns**: `ListJobRunAttemptsResponse`
- **Result**: `Task<ApiResult<ListJobRunAttemptsResponse, ListJobRunAttemptsError>> ListJobRunAttemptsAsResult(ListJobRunAttemptsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobRunAttemptsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobRunAttemptsRequest` | `src/AmazonEmr/Requests/Operations/ListJobRunAttemptsRequest.cs` |
| `ListJobRunAttemptsResponse` | `src/AmazonEmr/Models/ListJobRunAttemptsResponse.cs` |
| `ListJobRunAttemptsError` | `src/AmazonEmr/Errors/ListJobRunAttemptsError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### ListReleaseLabels

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListReleaseLabels(ListReleaseLabelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListReleaseLabelsError>> ListReleaseLabelsAsResult(ListReleaseLabelsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListReleaseLabelsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReleaseLabelsRequest` | `src/AmazonEmr/Requests/Operations/ListReleaseLabelsRequest.cs` |
| `XAmzTargetListReleaseLabels` | `src/AmazonEmr/Models/Enums/XAmzTargetListReleaseLabels.cs` |
| `ListReleaseLabelsError` | `src/AmazonEmr/Errors/ListReleaseLabelsError.cs` |

### ListSupportedInstanceTypes

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSupportedInstanceTypes(ListSupportedInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSupportedInstanceTypesError>> ListSupportedInstanceTypesAsResult(ListSupportedInstanceTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSupportedInstanceTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSupportedInstanceTypesRequest` | `src/AmazonEmr/Requests/Operations/ListSupportedInstanceTypesRequest.cs` |
| `XAmzTargetListSupportedInstanceTypes` | `src/AmazonEmr/Models/Enums/XAmzTargetListSupportedInstanceTypes.cs` |
| `ListSupportedInstanceTypesError` | `src/AmazonEmr/Errors/ListSupportedInstanceTypesError.cs` |

### PutAutoScalingPolicy

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutAutoScalingPolicy(PutAutoScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> PutAutoScalingPolicyAsResult(PutAutoScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PutAutoScalingPolicyRequest` | `src/AmazonEmr/Requests/Operations/PutAutoScalingPolicyRequest.cs` |
| `XAmzTargetPutAutoScalingPolicy` | `src/AmazonEmr/Models/Enums/XAmzTargetPutAutoScalingPolicy.cs` |

### PutBlockPublicAccessConfiguration

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutBlockPublicAccessConfiguration(PutBlockPublicAccessConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutBlockPublicAccessConfigurationError>> PutBlockPublicAccessConfigurationAsResult(PutBlockPublicAccessConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutBlockPublicAccessConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutBlockPublicAccessConfigurationRequest` | `src/AmazonEmr/Requests/Operations/PutBlockPublicAccessConfigurationRequest.cs` |
| `XAmzTargetPutBlockPublicAccessConfiguration` | `src/AmazonEmr/Models/Enums/XAmzTargetPutBlockPublicAccessConfiguration.cs` |
| `PutBlockPublicAccessConfigurationError` | `src/AmazonEmr/Errors/PutBlockPublicAccessConfigurationError.cs` |

### RemoveAutoScalingPolicy

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveAutoScalingPolicy(RemoveAutoScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> RemoveAutoScalingPolicyAsResult(RemoveAutoScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveAutoScalingPolicyRequest` | `src/AmazonEmr/Requests/Operations/RemoveAutoScalingPolicyRequest.cs` |
| `XAmzTargetRemoveAutoScalingPolicy` | `src/AmazonEmr/Models/Enums/XAmzTargetRemoveAutoScalingPolicy.cs` |

### RemoveTags

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTags(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveTagsError>> RemoveTagsAsResult(RemoveTagsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTagsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsRequest` | `src/AmazonEmr/Requests/Operations/RemoveTagsRequest.cs` |
| `XAmzTargetRemoveTags` | `src/AmazonEmr/Models/Enums/XAmzTargetRemoveTags.cs` |
| `RemoveTagsError` | `src/AmazonEmr/Errors/RemoveTagsError.cs` |

### RunJobFlow2

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RunJobFlow2(RunJobFlow2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RunJobFlow2Error>> RunJobFlow2AsResult(RunJobFlow2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RunJobFlow2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RunJobFlow2Request` | `src/AmazonEmr/Requests/Operations/RunJobFlow2Request.cs` |
| `XAmzTargetRunJobFlow` | `src/AmazonEmr/Models/Enums/XAmzTargetRunJobFlow.cs` |
| `RunJobFlow2Error` | `src/AmazonEmr/Errors/RunJobFlow2Error.cs` |

### SetKeepJobFlowAliveWhenNoSteps

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SetKeepJobFlowAliveWhenNoSteps(SetKeepJobFlowAliveWhenNoStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetKeepJobFlowAliveWhenNoStepsError>> SetKeepJobFlowAliveWhenNoStepsAsResult(SetKeepJobFlowAliveWhenNoStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetKeepJobFlowAliveWhenNoStepsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetKeepJobFlowAliveWhenNoStepsRequest` | `src/AmazonEmr/Requests/Operations/SetKeepJobFlowAliveWhenNoStepsRequest.cs` |
| `XAmzTargetSetKeepJobFlowAliveWhenNoSteps` | `src/AmazonEmr/Models/Enums/XAmzTargetSetKeepJobFlowAliveWhenNoSteps.cs` |
| `SetKeepJobFlowAliveWhenNoStepsError` | `src/AmazonEmr/Errors/SetKeepJobFlowAliveWhenNoStepsError.cs` |

### SetTerminationProtection

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SetTerminationProtection(SetTerminationProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetTerminationProtectionError>> SetTerminationProtectionAsResult(SetTerminationProtectionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetTerminationProtectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetTerminationProtectionRequest` | `src/AmazonEmr/Requests/Operations/SetTerminationProtectionRequest.cs` |
| `XAmzTargetSetTerminationProtection` | `src/AmazonEmr/Models/Enums/XAmzTargetSetTerminationProtection.cs` |
| `SetTerminationProtectionError` | `src/AmazonEmr/Errors/SetTerminationProtectionError.cs` |

### SetUnhealthyNodeReplacement

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SetUnhealthyNodeReplacement(SetUnhealthyNodeReplacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetUnhealthyNodeReplacementError>> SetUnhealthyNodeReplacementAsResult(SetUnhealthyNodeReplacementRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetUnhealthyNodeReplacementError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetUnhealthyNodeReplacementRequest` | `src/AmazonEmr/Requests/Operations/SetUnhealthyNodeReplacementRequest.cs` |
| `XAmzTargetSetUnhealthyNodeReplacement` | `src/AmazonEmr/Models/Enums/XAmzTargetSetUnhealthyNodeReplacement.cs` |
| `SetUnhealthyNodeReplacementError` | `src/AmazonEmr/Errors/SetUnhealthyNodeReplacementError.cs` |

### SetVisibleToAllUsers

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SetVisibleToAllUsers(SetVisibleToAllUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetVisibleToAllUsersError>> SetVisibleToAllUsersAsResult(SetVisibleToAllUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetVisibleToAllUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetVisibleToAllUsersRequest` | `src/AmazonEmr/Requests/Operations/SetVisibleToAllUsersRequest.cs` |
| `XAmzTargetSetVisibleToAllUsers` | `src/AmazonEmr/Models/Enums/XAmzTargetSetVisibleToAllUsers.cs` |
| `SetVisibleToAllUsersError` | `src/AmazonEmr/Errors/SetVisibleToAllUsersError.cs` |

### StartApplication

- **Auth**: `options.Sigv4`
- **Signature**: `StartApplication(StartApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartApplicationError>> StartApplicationAsResult(StartApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartApplicationRequest` | `src/AmazonEmr/Requests/Operations/StartApplicationRequest.cs` |
| `StartApplicationError` | `src/AmazonEmr/Errors/StartApplicationError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonEmr/Models/ServiceQuotaExceededException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### StopApplication

- **Auth**: `options.Sigv4`
- **Signature**: `StopApplication(StopApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopApplicationError>> StopApplicationAsResult(StopApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopApplicationRequest` | `src/AmazonEmr/Requests/Operations/StopApplicationRequest.cs` |
| `StopApplicationError` | `src/AmazonEmr/Errors/StopApplicationError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### TerminateJobFlows

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TerminateJobFlows(TerminateJobFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TerminateJobFlowsError>> TerminateJobFlowsAsResult(TerminateJobFlowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TerminateJobFlowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TerminateJobFlowsRequest` | `src/AmazonEmr/Requests/Operations/TerminateJobFlowsRequest.cs` |
| `XAmzTargetTerminateJobFlows` | `src/AmazonEmr/Models/Enums/XAmzTargetTerminateJobFlows.cs` |
| `TerminateJobFlowsError` | `src/AmazonEmr/Errors/TerminateJobFlowsError.cs` |

### TerminateSession

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TerminateSession(TerminateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TerminateSessionError>> TerminateSessionAsResult(TerminateSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TerminateSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TerminateSessionRequest` | `src/AmazonEmr/Requests/Operations/TerminateSessionRequest.cs` |
| `XAmzTargetTerminateSession` | `src/AmazonEmr/Models/Enums/XAmzTargetTerminateSession.cs` |
| `TerminateSessionError` | `src/AmazonEmr/Errors/TerminateSessionError.cs` |

