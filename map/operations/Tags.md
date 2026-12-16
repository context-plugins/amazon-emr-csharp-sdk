<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tags — operations

Accessor: `client.Tags` · Source: `src/AmazonEmr/Api/Tags.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTags2

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddTags2(AddTags2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddTags2Error>> AddTags2AsResult(AddTags2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTags2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTags2Request` | `src/AmazonEmr/Requests/Tags/AddTags2Request.cs` |
| `XAmzTargetAddTags` | `src/AmazonEmr/Models/Enums/XAmzTargetAddTags.cs` |
| `AddTags2Error` | `src/AmazonEmr/Errors/AddTags2Error.cs` |

### ListTagsForResource

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ListTagsForResourceResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonEmr/Requests/Tags/ListTagsForResourceRequest.cs` |
| `ListTagsForResourceResponse` | `src/AmazonEmr/Models/ListTagsForResourceResponse.cs` |
| `ListTagsForResourceError` | `src/AmazonEmr/Errors/ListTagsForResourceError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### RemoveTags2

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTags2(RemoveTags2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveTags2Error>> RemoveTags2AsResult(RemoveTags2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTags2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTags2Request` | `src/AmazonEmr/Requests/Tags/RemoveTags2Request.cs` |
| `XAmzTargetRemoveTags` | `src/AmazonEmr/Models/Enums/XAmzTargetRemoveTags.cs` |
| `RemoveTags2Error` | `src/AmazonEmr/Errors/RemoveTags2Error.cs` |

### TagResource

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonEmr/Requests/Tags/TagResourceRequest.cs` |
| `TagsRequest` | `src/AmazonEmr/Models/TagsRequest.cs` |
| `TagResourceError` | `src/AmazonEmr/Errors/TagResourceError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### UntagResource

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonEmr/Requests/Tags/UntagResourceRequest.cs` |
| `UntagResourceError` | `src/AmazonEmr/Errors/UntagResourceError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

