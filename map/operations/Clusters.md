<!-- Generated file — do not edit; regenerated with the SDK. -->

# Clusters — operations

Accessor: `client.Clusters` · Source: `src/AmazonEmr/Api/Clusters.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeCluster

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCluster(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeClusterError>> DescribeClusterAsResult(DescribeClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeClusterRequest` | `src/AmazonEmr/Requests/Clusters/DescribeClusterRequest.cs` |
| `XAmzTargetAmazonEmrClustersApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrClustersApi.cs` |
| `DescribeClusterError` | `src/AmazonEmr/Errors/DescribeClusterError.cs` |

### ListClusters

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListClusters(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListClustersError>> ListClustersAsResult(ListClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListClustersRequest` | `src/AmazonEmr/Requests/Clusters/ListClustersRequest.cs` |
| `XAmzTargetListClusters` | `src/AmazonEmr/Models/Enums/XAmzTargetListClusters.cs` |
| `ListClustersError` | `src/AmazonEmr/Errors/ListClustersError.cs` |

### ModifyCluster

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ModifyCluster(ModifyClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyClusterError>> ModifyClusterAsResult(ModifyClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyClusterRequest` | `src/AmazonEmr/Requests/Clusters/ModifyClusterRequest.cs` |
| `XAmzTargetModifyCluster` | `src/AmazonEmr/Models/Enums/XAmzTargetModifyCluster.cs` |
| `ModifyClusterError` | `src/AmazonEmr/Errors/ModifyClusterError.cs` |

### RunJobFlow

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RunJobFlow(RunJobFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RunJobFlowError>> RunJobFlowAsResult(RunJobFlowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RunJobFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RunJobFlowRequest` | `src/AmazonEmr/Requests/Clusters/RunJobFlowRequest.cs` |
| `XAmzTargetRunJobFlow` | `src/AmazonEmr/Models/Enums/XAmzTargetRunJobFlow.cs` |
| `RunJobFlowError` | `src/AmazonEmr/Errors/RunJobFlowError.cs` |

