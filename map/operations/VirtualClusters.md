<!-- Generated file — do not edit; regenerated with the SDK. -->

# VirtualClusters — operations

Accessor: `client.VirtualClusters` · Source: `src/AmazonEmr/Api/VirtualClusters.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateVirtualCluster

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateVirtualCluster(CreateVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateVirtualClusterResponse`
- **Result**: `Task<ApiResult<CreateVirtualClusterResponse, CreateVirtualClusterError>> CreateVirtualClusterAsResult(CreateVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateVirtualClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEksRequestThrottledException([NotNullWhen(true)] out EksRequestThrottledException? value)` [429] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateVirtualClusterRequest` | `src/AmazonEmr/Requests/VirtualClusters/CreateVirtualClusterRequest.cs` |
| `VirtualclustersRequest` | `src/AmazonEmr/Models/VirtualclustersRequest.cs` |
| `CreateVirtualClusterResponse` | `src/AmazonEmr/Models/CreateVirtualClusterResponse.cs` |
| `CreateVirtualClusterError` | `src/AmazonEmr/Errors/CreateVirtualClusterError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EksRequestThrottledException` | `src/AmazonEmr/Models/EksRequestThrottledException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### DeleteVirtualCluster

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteVirtualCluster(DeleteVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DeleteVirtualClusterResponse`
- **Result**: `Task<ApiResult<DeleteVirtualClusterResponse, DeleteVirtualClusterError>> DeleteVirtualClusterAsResult(DeleteVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteVirtualClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteVirtualClusterRequest` | `src/AmazonEmr/Requests/VirtualClusters/DeleteVirtualClusterRequest.cs` |
| `DeleteVirtualClusterResponse` | `src/AmazonEmr/Models/DeleteVirtualClusterResponse.cs` |
| `DeleteVirtualClusterError` | `src/AmazonEmr/Errors/DeleteVirtualClusterError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### DescribeVirtualCluster

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeVirtualCluster(DescribeVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DescribeVirtualClusterResponse`
- **Result**: `Task<ApiResult<DescribeVirtualClusterResponse, DescribeVirtualClusterError>> DescribeVirtualClusterAsResult(DescribeVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeVirtualClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeVirtualClusterRequest` | `src/AmazonEmr/Requests/VirtualClusters/DescribeVirtualClusterRequest.cs` |
| `DescribeVirtualClusterResponse` | `src/AmazonEmr/Models/DescribeVirtualClusterResponse.cs` |
| `DescribeVirtualClusterError` | `src/AmazonEmr/Errors/DescribeVirtualClusterError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### ListVirtualClusters

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListVirtualClusters(ListVirtualClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `containerProviderId` ← `ContainerProviderId`, `containerProviderType` ← `ContainerProviderType`, `createdAfter` ← `CreatedAfter`, `createdBefore` ← `CreatedBefore`, `states` ← `States`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`, `eksAccessEntryIntegrated` ← `EksAccessEntryIntegrated`
- **Returns**: `ListVirtualClustersResponse`
- **Result**: `Task<ApiResult<ListVirtualClustersResponse, ListVirtualClustersError>> ListVirtualClustersAsResult(ListVirtualClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListVirtualClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListVirtualClustersRequest` | `src/AmazonEmr/Requests/VirtualClusters/ListVirtualClustersRequest.cs` |
| `ContainerProviderType` | `src/AmazonEmr/Models/Enums/ContainerProviderType.cs` |
| `StateListVirtualClusters` | `src/AmazonEmr/Models/Enums/StateListVirtualClusters.cs` |
| `ListVirtualClustersResponse` | `src/AmazonEmr/Models/ListVirtualClustersResponse.cs` |
| `ListVirtualClustersError` | `src/AmazonEmr/Errors/ListVirtualClustersError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### UpdateVirtualCluster

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateVirtualCluster(UpdateVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UpdateVirtualClusterResponse`
- **Result**: `Task<ApiResult<UpdateVirtualClusterResponse, UpdateVirtualClusterError>> UpdateVirtualClusterAsResult(UpdateVirtualClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateVirtualClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateVirtualClusterRequest` | `src/AmazonEmr/Requests/VirtualClusters/UpdateVirtualClusterRequest.cs` |
| `VirtualclustersRequestUpdateVirtualCluster` | `src/AmazonEmr/Models/VirtualclustersRequestUpdateVirtualCluster.cs` |
| `UpdateVirtualClusterResponse` | `src/AmazonEmr/Models/UpdateVirtualClusterResponse.cs` |
| `UpdateVirtualClusterError` | `src/AmazonEmr/Errors/UpdateVirtualClusterError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

