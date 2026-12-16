<!-- Generated file — do not edit; regenerated with the SDK. -->

# Endpoints — operations

Accessor: `client.Endpoints` · Source: `src/AmazonEmr/Api/Endpoints.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateManagedEndpoint

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateManagedEndpoint(CreateManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VirtualClusterId`
- **Returns**: `CreateManagedEndpointResponse`
- **Result**: `Task<ApiResult<CreateManagedEndpointResponse, CreateManagedEndpointError>> CreateManagedEndpointAsResult(CreateManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateManagedEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateManagedEndpointRequest` | `src/AmazonEmr/Requests/Endpoints/CreateManagedEndpointRequest.cs` |
| `VirtualclustersEndpointsRequest` | `src/AmazonEmr/Models/VirtualclustersEndpointsRequest.cs` |
| `CreateManagedEndpointResponse` | `src/AmazonEmr/Models/CreateManagedEndpointResponse.cs` |
| `CreateManagedEndpointError` | `src/AmazonEmr/Errors/CreateManagedEndpointError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### DeleteManagedEndpoint

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteManagedEndpoint(DeleteManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `VirtualClusterId`
- **Returns**: `DeleteManagedEndpointResponse`
- **Result**: `Task<ApiResult<DeleteManagedEndpointResponse, DeleteManagedEndpointError>> DeleteManagedEndpointAsResult(DeleteManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteManagedEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteManagedEndpointRequest` | `src/AmazonEmr/Requests/Endpoints/DeleteManagedEndpointRequest.cs` |
| `DeleteManagedEndpointResponse` | `src/AmazonEmr/Models/DeleteManagedEndpointResponse.cs` |
| `DeleteManagedEndpointError` | `src/AmazonEmr/Errors/DeleteManagedEndpointError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### DescribeManagedEndpoint

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeManagedEndpoint(DescribeManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `VirtualClusterId`
- **Returns**: `DescribeManagedEndpointResponse`
- **Result**: `Task<ApiResult<DescribeManagedEndpointResponse, DescribeManagedEndpointError>> DescribeManagedEndpointAsResult(DescribeManagedEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeManagedEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeManagedEndpointRequest` | `src/AmazonEmr/Requests/Endpoints/DescribeManagedEndpointRequest.cs` |
| `DescribeManagedEndpointResponse` | `src/AmazonEmr/Models/DescribeManagedEndpointResponse.cs` |
| `DescribeManagedEndpointError` | `src/AmazonEmr/Errors/DescribeManagedEndpointError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### GetSessionEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `GetSessionEndpoint(GetSessionEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `SessionId`
- **Returns**: `GetSessionEndpointResponse`
- **Result**: `Task<ApiResult<GetSessionEndpointResponse, GetSessionEndpointError>> GetSessionEndpointAsResult(GetSessionEndpointRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSessionEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionEndpointRequest` | `src/AmazonEmr/Requests/Endpoints/GetSessionEndpointRequest.cs` |
| `GetSessionEndpointResponse` | `src/AmazonEmr/Models/GetSessionEndpointResponse.cs` |
| `GetSessionEndpointError` | `src/AmazonEmr/Errors/GetSessionEndpointError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### ListManagedEndpoints

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListManagedEndpoints(ListManagedEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `VirtualClusterId`
- **Query params (wire ← C#)**: `createdBefore` ← `CreatedBefore`, `createdAfter` ← `CreatedAfter`, `types` ← `Types`, `states` ← `States`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListManagedEndpointsResponse`
- **Result**: `Task<ApiResult<ListManagedEndpointsResponse, ListManagedEndpointsError>> ListManagedEndpointsAsResult(ListManagedEndpointsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListManagedEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListManagedEndpointsRequest` | `src/AmazonEmr/Requests/Endpoints/ListManagedEndpointsRequest.cs` |
| `StateListManagedEndpoints` | `src/AmazonEmr/Models/Enums/StateListManagedEndpoints.cs` |
| `ListManagedEndpointsResponse` | `src/AmazonEmr/Models/ListManagedEndpointsResponse.cs` |
| `ListManagedEndpointsError` | `src/AmazonEmr/Errors/ListManagedEndpointsError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

