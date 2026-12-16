<!-- Generated file — do not edit; regenerated with the SDK. -->

# StepApi — operations

Accessor: `client.StepApi` · Source: `src/AmazonEmr/Api/StepApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelSteps

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CancelSteps(CancelStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelStepsError>> CancelStepsAsResult(CancelStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelStepsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelStepsRequest` | `src/AmazonEmr/Requests/StepApi/CancelStepsRequest.cs` |
| `XAmzTargetAmazonEmrStepApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrStepApi.cs` |
| `CancelStepsError` | `src/AmazonEmr/Errors/CancelStepsError.cs` |

### DescribeStep

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeStep(DescribeStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeStepError>> DescribeStepAsResult(DescribeStepRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeStepError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeStepRequest` | `src/AmazonEmr/Requests/StepApi/DescribeStepRequest.cs` |
| `XAmzTargetDescribeStep` | `src/AmazonEmr/Models/Enums/XAmzTargetDescribeStep.cs` |
| `DescribeStepError` | `src/AmazonEmr/Errors/DescribeStepError.cs` |

### ListSteps

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSteps(ListStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListStepsError>> ListStepsAsResult(ListStepsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListStepsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStepsRequest` | `src/AmazonEmr/Requests/StepApi/ListStepsRequest.cs` |
| `XAmzTargetListSteps` | `src/AmazonEmr/Models/Enums/XAmzTargetListSteps.cs` |
| `ListStepsError` | `src/AmazonEmr/Errors/ListStepsError.cs` |

