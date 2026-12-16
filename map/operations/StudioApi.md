<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioApi — operations

Accessor: `client.StudioApi` · Source: `src/AmazonEmr/Api/StudioApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStudio

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateStudio(CreateStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateStudioError>> CreateStudioAsResult(CreateStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateStudioError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStudioRequest` | `src/AmazonEmr/Requests/StudioApi/CreateStudioRequest.cs` |
| `XAmzTargetAmazonEmrStudioApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrStudioApi.cs` |
| `CreateStudioError` | `src/AmazonEmr/Errors/CreateStudioError.cs` |

### DeleteStudio

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStudio(DeleteStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteStudioError>> DeleteStudioAsResult(DeleteStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteStudioError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStudioRequest` | `src/AmazonEmr/Requests/StudioApi/DeleteStudioRequest.cs` |
| `XAmzTargetDeleteStudio` | `src/AmazonEmr/Models/Enums/XAmzTargetDeleteStudio.cs` |
| `DeleteStudioError` | `src/AmazonEmr/Errors/DeleteStudioError.cs` |

### DescribeStudio

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStudio(DescribeStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeStudioError>> DescribeStudioAsResult(DescribeStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeStudioError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStudioRequest` | `src/AmazonEmr/Requests/StudioApi/DescribeStudioRequest.cs` |
| `XAmzTargetDescribeStudio` | `src/AmazonEmr/Models/Enums/XAmzTargetDescribeStudio.cs` |
| `DescribeStudioError` | `src/AmazonEmr/Errors/DescribeStudioError.cs` |

### ListStudios

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStudios(ListStudiosRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListStudiosError>> ListStudiosAsResult(ListStudiosRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStudiosError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStudiosRequest` | `src/AmazonEmr/Requests/StudioApi/ListStudiosRequest.cs` |
| `XAmzTargetListStudios` | `src/AmazonEmr/Models/Enums/XAmzTargetListStudios.cs` |
| `ListStudiosError` | `src/AmazonEmr/Errors/ListStudiosError.cs` |

### UpdateStudio

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStudio(UpdateStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateStudioError>> UpdateStudioAsResult(UpdateStudioRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateStudioError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStudioRequest` | `src/AmazonEmr/Requests/StudioApi/UpdateStudioRequest.cs` |
| `XAmzTargetUpdateStudio` | `src/AmazonEmr/Models/Enums/XAmzTargetUpdateStudio.cs` |
| `UpdateStudioError` | `src/AmazonEmr/Errors/UpdateStudioError.cs` |

