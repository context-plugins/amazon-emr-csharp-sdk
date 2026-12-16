<!-- Generated file — do not edit; regenerated with the SDK. -->

# Applications — operations

Accessor: `client.Applications` · Source: `src/AmazonEmr/Api/Applications.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateApplicationResponse`
- **Result**: `Task<ApiResult<CreateApplicationResponse, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationRequest` | `src/AmazonEmr/Requests/Applications/CreateApplicationRequest.cs` |
| `ApplicationsRequest` | `src/AmazonEmr/Models/ApplicationsRequest.cs` |
| `CreateApplicationResponse` | `src/AmazonEmr/Models/CreateApplicationResponse.cs` |
| `CreateApplicationError` | `src/AmazonEmr/Errors/CreateApplicationError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonEmr/Models/ConflictException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### DeleteApplication

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationRequest` | `src/AmazonEmr/Requests/Applications/DeleteApplicationRequest.cs` |
| `DeleteApplicationError` | `src/AmazonEmr/Errors/DeleteApplicationError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### GetApplication

- **Auth**: `options.Sigv4`
- **Signature**: `GetApplication(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `GetApplicationResponse`
- **Result**: `Task<ApiResult<GetApplicationResponse, GetApplicationError>> GetApplicationAsResult(GetApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetApplicationRequest` | `src/AmazonEmr/Requests/Applications/GetApplicationRequest.cs` |
| `GetApplicationResponse` | `src/AmazonEmr/Models/GetApplicationResponse.cs` |
| `GetApplicationError` | `src/AmazonEmr/Errors/GetApplicationError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### ListApplications

- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `states` ← `States`
- **Returns**: `ListApplicationsResponse`
- **Result**: `Task<ApiResult<ListApplicationsResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsRequest` | `src/AmazonEmr/Requests/Applications/ListApplicationsRequest.cs` |
| `ListApplicationsResponse` | `src/AmazonEmr/Models/ListApplicationsResponse.cs` |
| `ListApplicationsError` | `src/AmazonEmr/Errors/ListApplicationsError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### UpdateApplication

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `UpdateApplicationResponse`
- **Result**: `Task<ApiResult<UpdateApplicationResponse, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationRequest` | `src/AmazonEmr/Requests/Applications/UpdateApplicationRequest.cs` |
| `ApplicationsRequestUpdateApplication` | `src/AmazonEmr/Models/ApplicationsRequestUpdateApplication.cs` |
| `UpdateApplicationResponse` | `src/AmazonEmr/Models/UpdateApplicationResponse.cs` |
| `UpdateApplicationError` | `src/AmazonEmr/Errors/UpdateApplicationError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

