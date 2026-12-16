<!-- Generated file — do not edit; regenerated with the SDK. -->

# NotebookExecutionApi — operations

Accessor: `client.NotebookExecutionApi` · Source: `src/AmazonEmr/Api/NotebookExecutionApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeNotebookExecution

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeNotebookExecution(DescribeNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeNotebookExecutionError>> DescribeNotebookExecutionAsResult(DescribeNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeNotebookExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeNotebookExecutionRequest` | `src/AmazonEmr/Requests/NotebookExecutionApi/DescribeNotebookExecutionRequest.cs` |
| `XAmzTargetAmazonEmrNotebookExecutionApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrNotebookExecutionApi.cs` |
| `DescribeNotebookExecutionError` | `src/AmazonEmr/Errors/DescribeNotebookExecutionError.cs` |

### ListNotebookExecutions

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListNotebookExecutions(ListNotebookExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListNotebookExecutionsError>> ListNotebookExecutionsAsResult(ListNotebookExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListNotebookExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListNotebookExecutionsRequest` | `src/AmazonEmr/Requests/NotebookExecutionApi/ListNotebookExecutionsRequest.cs` |
| `XAmzTargetListNotebookExecutions` | `src/AmazonEmr/Models/Enums/XAmzTargetListNotebookExecutions.cs` |
| `ListNotebookExecutionsError` | `src/AmazonEmr/Errors/ListNotebookExecutionsError.cs` |

### StartNotebookExecution

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartNotebookExecution(StartNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartNotebookExecutionError>> StartNotebookExecutionAsResult(StartNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartNotebookExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartNotebookExecutionRequest` | `src/AmazonEmr/Requests/NotebookExecutionApi/StartNotebookExecutionRequest.cs` |
| `XAmzTargetStartNotebookExecution` | `src/AmazonEmr/Models/Enums/XAmzTargetStartNotebookExecution.cs` |
| `StartNotebookExecutionError` | `src/AmazonEmr/Errors/StartNotebookExecutionError.cs` |

### StopNotebookExecution

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StopNotebookExecution(StopNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopNotebookExecutionError>> StopNotebookExecutionAsResult(StopNotebookExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopNotebookExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopNotebookExecutionRequest` | `src/AmazonEmr/Requests/NotebookExecutionApi/StopNotebookExecutionRequest.cs` |
| `XAmzTargetStopNotebookExecution` | `src/AmazonEmr/Models/Enums/XAmzTargetStopNotebookExecution.cs` |
| `StopNotebookExecutionError` | `src/AmazonEmr/Errors/StopNotebookExecutionError.cs` |

