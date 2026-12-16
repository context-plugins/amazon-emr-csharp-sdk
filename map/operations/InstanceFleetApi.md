<!-- Generated file — do not edit; regenerated with the SDK. -->

# InstanceFleetApi — operations

Accessor: `client.InstanceFleetApi` · Source: `src/AmazonEmr/Api/InstanceFleetApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddInstanceFleet

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddInstanceFleet(AddInstanceFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddInstanceFleetError>> AddInstanceFleetAsResult(AddInstanceFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddInstanceFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddInstanceFleetRequest` | `src/AmazonEmr/Requests/InstanceFleetApi/AddInstanceFleetRequest.cs` |
| `XAmzTargetAmazonEmrInstanceFleetApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrInstanceFleetApi.cs` |
| `AddInstanceFleetError` | `src/AmazonEmr/Errors/AddInstanceFleetError.cs` |

### ListInstanceFleets

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListInstanceFleets(ListInstanceFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListInstanceFleetsError>> ListInstanceFleetsAsResult(ListInstanceFleetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstanceFleetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstanceFleetsRequest` | `src/AmazonEmr/Requests/InstanceFleetApi/ListInstanceFleetsRequest.cs` |
| `XAmzTargetListInstanceFleets` | `src/AmazonEmr/Models/Enums/XAmzTargetListInstanceFleets.cs` |
| `ListInstanceFleetsError` | `src/AmazonEmr/Errors/ListInstanceFleetsError.cs` |

### ModifyInstanceFleet

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ModifyInstanceFleet(ModifyInstanceFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyInstanceFleetError>> ModifyInstanceFleetAsResult(ModifyInstanceFleetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyInstanceFleetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyInstanceFleetRequest` | `src/AmazonEmr/Requests/InstanceFleetApi/ModifyInstanceFleetRequest.cs` |
| `XAmzTargetModifyInstanceFleet` | `src/AmazonEmr/Models/Enums/XAmzTargetModifyInstanceFleet.cs` |
| `ModifyInstanceFleetError` | `src/AmazonEmr/Errors/ModifyInstanceFleetError.cs` |

