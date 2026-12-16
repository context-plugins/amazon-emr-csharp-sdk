<!-- Generated file — do not edit; regenerated with the SDK. -->

# ManagedScalingPolicyApi — operations

Accessor: `client.ManagedScalingPolicyApi` · Source: `src/AmazonEmr/Api/ManagedScalingPolicyApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetManagedScalingPolicy

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetManagedScalingPolicy(GetManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> GetManagedScalingPolicyAsResult(GetManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetManagedScalingPolicyRequest` | `src/AmazonEmr/Requests/ManagedScalingPolicyApi/GetManagedScalingPolicyRequest.cs` |
| `XAmzTargetAmazonEmrManagedScalingPolicyApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrManagedScalingPolicyApi.cs` |

### PutManagedScalingPolicy

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutManagedScalingPolicy(PutManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> PutManagedScalingPolicyAsResult(PutManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PutManagedScalingPolicyRequest` | `src/AmazonEmr/Requests/ManagedScalingPolicyApi/PutManagedScalingPolicyRequest.cs` |
| `XAmzTargetPutManagedScalingPolicy` | `src/AmazonEmr/Models/Enums/XAmzTargetPutManagedScalingPolicy.cs` |

### RemoveManagedScalingPolicy

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveManagedScalingPolicy(RemoveManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> RemoveManagedScalingPolicyAsResult(RemoveManagedScalingPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `RemoveManagedScalingPolicyRequest` | `src/AmazonEmr/Requests/ManagedScalingPolicyApi/RemoveManagedScalingPolicyRequest.cs` |
| `XAmzTargetRemoveManagedScalingPolicy` | `src/AmazonEmr/Models/Enums/XAmzTargetRemoveManagedScalingPolicy.cs` |

