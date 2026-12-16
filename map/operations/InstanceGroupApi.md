<!-- Generated file — do not edit; regenerated with the SDK. -->

# InstanceGroupApi — operations

Accessor: `client.InstanceGroupApi` · Source: `src/AmazonEmr/Api/InstanceGroupApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddInstanceGroups

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddInstanceGroups(AddInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddInstanceGroupsError>> AddInstanceGroupsAsResult(AddInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddInstanceGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddInstanceGroupsRequest` | `src/AmazonEmr/Requests/InstanceGroupApi/AddInstanceGroupsRequest.cs` |
| `XAmzTargetAmazonEmrInstanceGroupApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrInstanceGroupApi.cs` |
| `AddInstanceGroupsError` | `src/AmazonEmr/Errors/AddInstanceGroupsError.cs` |

### ListInstanceGroups

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListInstanceGroups(ListInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListInstanceGroupsError>> ListInstanceGroupsAsResult(ListInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstanceGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstanceGroupsRequest` | `src/AmazonEmr/Requests/InstanceGroupApi/ListInstanceGroupsRequest.cs` |
| `XAmzTargetListInstanceGroups` | `src/AmazonEmr/Models/Enums/XAmzTargetListInstanceGroups.cs` |
| `ListInstanceGroupsError` | `src/AmazonEmr/Errors/ListInstanceGroupsError.cs` |

### ModifyInstanceGroups

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ModifyInstanceGroups(ModifyInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyInstanceGroupsError>> ModifyInstanceGroupsAsResult(ModifyInstanceGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyInstanceGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyInstanceGroupsRequest` | `src/AmazonEmr/Requests/InstanceGroupApi/ModifyInstanceGroupsRequest.cs` |
| `XAmzTargetModifyInstanceGroups` | `src/AmazonEmr/Models/Enums/XAmzTargetModifyInstanceGroups.cs` |
| `ModifyInstanceGroupsError` | `src/AmazonEmr/Errors/ModifyInstanceGroupsError.cs` |

