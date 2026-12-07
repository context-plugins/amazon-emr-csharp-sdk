<!-- Generated file — do not edit; regenerated with the SDK. -->

# StudioSessionMapping — operations

Accessor: `client.StudioSessionMapping` · Source: `src/AmazonEmr/Api/StudioSessionMapping.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateStudioSessionMapping

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateStudioSessionMapping(CreateStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateStudioSessionMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateStudioSessionMappingRequest` | `src/AmazonEmr/Requests/StudioSessionMapping/CreateStudioSessionMappingRequest.cs` |
| `XAmzTargetAmazonEmrStudioSessionMappingApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrStudioSessionMappingApi.cs` |
| `CreateStudioSessionMappingError` | `src/AmazonEmr/Errors/CreateStudioSessionMappingError.cs` |

### DeleteStudioSessionMapping

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteStudioSessionMapping(DeleteStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStudioSessionMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStudioSessionMappingRequest` | `src/AmazonEmr/Requests/StudioSessionMapping/DeleteStudioSessionMappingRequest.cs` |
| `XAmzTargetDeleteStudioSessionMapping` | `src/AmazonEmr/Models/Enums/XAmzTargetDeleteStudioSessionMapping.cs` |
| `DeleteStudioSessionMappingError` | `src/AmazonEmr/Errors/DeleteStudioSessionMappingError.cs` |

### GetStudioSessionMapping

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStudioSessionMapping(GetStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetStudioSessionMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStudioSessionMappingRequest` | `src/AmazonEmr/Requests/StudioSessionMapping/GetStudioSessionMappingRequest.cs` |
| `XAmzTargetGetStudioSessionMapping` | `src/AmazonEmr/Models/Enums/XAmzTargetGetStudioSessionMapping.cs` |
| `GetStudioSessionMappingError` | `src/AmazonEmr/Errors/GetStudioSessionMappingError.cs` |

### ListStudioSessionMappings

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStudioSessionMappings(ListStudioSessionMappingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListStudioSessionMappingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStudioSessionMappingsRequest` | `src/AmazonEmr/Requests/StudioSessionMapping/ListStudioSessionMappingsRequest.cs` |
| `XAmzTargetListStudioSessionMappings` | `src/AmazonEmr/Models/Enums/XAmzTargetListStudioSessionMappings.cs` |
| `ListStudioSessionMappingsError` | `src/AmazonEmr/Errors/ListStudioSessionMappingsError.cs` |

### UpdateStudioSessionMapping

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateStudioSessionMapping(UpdateStudioSessionMappingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateStudioSessionMappingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateStudioSessionMappingRequest` | `src/AmazonEmr/Requests/StudioSessionMapping/UpdateStudioSessionMappingRequest.cs` |
| `XAmzTargetUpdateStudioSessionMapping` | `src/AmazonEmr/Models/Enums/XAmzTargetUpdateStudioSessionMapping.cs` |
| `UpdateStudioSessionMappingError` | `src/AmazonEmr/Errors/UpdateStudioSessionMappingError.cs` |

