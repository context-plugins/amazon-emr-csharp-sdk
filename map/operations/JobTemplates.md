<!-- Generated file — do not edit; regenerated with the SDK. -->

# JobTemplates — operations

Accessor: `client.JobTemplates` · Source: `src/AmazonEmr/Api/JobTemplates.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateJobTemplate

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateJobTemplate(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateJobTemplateResponse`
- **Result**: `Task<ApiResult<CreateJobTemplateResponse, CreateJobTemplateError>> CreateJobTemplateAsResult(CreateJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateJobTemplateRequest` | `src/AmazonEmr/Requests/JobTemplates/CreateJobTemplateRequest.cs` |
| `JobtemplatesRequest` | `src/AmazonEmr/Models/JobtemplatesRequest.cs` |
| `CreateJobTemplateResponse` | `src/AmazonEmr/Models/CreateJobTemplateResponse.cs` |
| `CreateJobTemplateError` | `src/AmazonEmr/Errors/CreateJobTemplateError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### DeleteJobTemplate

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteJobTemplate(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DeleteJobTemplateResponse`
- **Result**: `Task<ApiResult<DeleteJobTemplateResponse, DeleteJobTemplateError>> DeleteJobTemplateAsResult(DeleteJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteJobTemplateRequest` | `src/AmazonEmr/Requests/JobTemplates/DeleteJobTemplateRequest.cs` |
| `DeleteJobTemplateResponse` | `src/AmazonEmr/Models/DeleteJobTemplateResponse.cs` |
| `DeleteJobTemplateError` | `src/AmazonEmr/Errors/DeleteJobTemplateError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### DescribeJobTemplate

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeJobTemplate(DescribeJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DescribeJobTemplateResponse`
- **Result**: `Task<ApiResult<DescribeJobTemplateResponse, DescribeJobTemplateError>> DescribeJobTemplateAsResult(DescribeJobTemplateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeJobTemplateError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeJobTemplateRequest` | `src/AmazonEmr/Requests/JobTemplates/DescribeJobTemplateRequest.cs` |
| `DescribeJobTemplateResponse` | `src/AmazonEmr/Models/DescribeJobTemplateResponse.cs` |
| `DescribeJobTemplateError` | `src/AmazonEmr/Errors/DescribeJobTemplateError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### ListJobTemplates

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListJobTemplates(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `createdAfter` ← `CreatedAfter`, `createdBefore` ← `CreatedBefore`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListJobTemplatesResponse`
- **Result**: `Task<ApiResult<ListJobTemplatesResponse, ListJobTemplatesError>> ListJobTemplatesAsResult(ListJobTemplatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListJobTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListJobTemplatesRequest` | `src/AmazonEmr/Requests/JobTemplates/ListJobTemplatesRequest.cs` |
| `ListJobTemplatesResponse` | `src/AmazonEmr/Models/ListJobTemplatesResponse.cs` |
| `ListJobTemplatesError` | `src/AmazonEmr/Errors/ListJobTemplatesError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

