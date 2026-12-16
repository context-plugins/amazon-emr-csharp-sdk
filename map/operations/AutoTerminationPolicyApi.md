<!-- Generated file — do not edit; regenerated with the SDK. -->

# AutoTerminationPolicyApi — operations

Accessor: `client.AutoTerminationPolicyApi` · Source: `src/AmazonEmr/Api/AutoTerminationPolicyApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAutoTerminationPolicy

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAutoTerminationPolicy(GetAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> GetAutoTerminationPolicyAsResult(GetAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetAutoTerminationPolicyRequest` | `src/AmazonEmr/Requests/AutoTerminationPolicyApi/GetAutoTerminationPolicyRequest.cs` |
| `XAmzTarget` | `src/AmazonEmr/Models/Enums/XAmzTarget.cs` |

### PutAutoTerminationPolicy

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutAutoTerminationPolicy(PutAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> PutAutoTerminationPolicyAsResult(PutAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PutAutoTerminationPolicyRequest` | `src/AmazonEmr/Requests/AutoTerminationPolicyApi/PutAutoTerminationPolicyRequest.cs` |
| `XAmzTargetPutAutoTerminationPolicy` | `src/AmazonEmr/Models/Enums/XAmzTargetPutAutoTerminationPolicy.cs` |

### RemoveAutoTerminationPolicy

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveAutoTerminationPolicy(RemoveAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> RemoveAutoTerminationPolicyAsResult(RemoveAutoTerminationPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveAutoTerminationPolicyRequest` | `src/AmazonEmr/Requests/AutoTerminationPolicyApi/RemoveAutoTerminationPolicyRequest.cs` |
| `XAmzTargetRemoveAutoTerminationPolicy` | `src/AmazonEmr/Models/Enums/XAmzTargetRemoveAutoTerminationPolicy.cs` |

