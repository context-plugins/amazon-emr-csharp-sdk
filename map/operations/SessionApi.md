<!-- Generated file — do not edit; regenerated with the SDK. -->

# SessionApi — operations

Accessor: `client.SessionApi` · Source: `src/AmazonEmr/Api/SessionApi.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSession

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSession(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetSessionError>> GetSessionAsResult(GetSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionRequest` | `src/AmazonEmr/Requests/SessionApi/GetSessionRequest.cs` |
| `XAmzTargetAmazonEmrSessionApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrSessionApi.cs` |
| `GetSessionError` | `src/AmazonEmr/Errors/GetSessionError.cs` |

### GetSessionAmazonEmrSessionApi

- **Auth**: `options.Sigv4`
- **Signature**: `GetSessionAmazonEmrSessionApi(GetSessionAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `SessionId`
- **Returns**: `GetSessionResponse`
- **Result**: `Task<ApiResult<GetSessionResponse, GetSessionAmazonEmrSessionApiError>> GetSessionAmazonEmrSessionApiAsResult(GetSessionAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSessionAmazonEmrSessionApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSessionAmazonEmrSessionApiRequest` | `src/AmazonEmr/Requests/SessionApi/GetSessionAmazonEmrSessionApiRequest.cs` |
| `GetSessionResponse` | `src/AmazonEmr/Models/GetSessionResponse.cs` |
| `GetSessionAmazonEmrSessionApiError` | `src/AmazonEmr/Errors/GetSessionAmazonEmrSessionApiError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### ListSessions

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSessions(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSessionsError>> ListSessionsAsResult(ListSessionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSessionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSessionsRequest` | `src/AmazonEmr/Requests/SessionApi/ListSessionsRequest.cs` |
| `XAmzTargetListSessions` | `src/AmazonEmr/Models/Enums/XAmzTargetListSessions.cs` |
| `ListSessionsError` | `src/AmazonEmr/Errors/ListSessionsError.cs` |

### ListSessionsAmazonEmrSessionApi

- **Auth**: `options.Sigv4`
- **Signature**: `ListSessionsAmazonEmrSessionApi(ListSessionsAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Query params (wire ← C#)**: `nextToken` ← `NextToken`, `maxResults` ← `MaxResults`, `states` ← `States`, `createdAtAfter` ← `CreatedAtAfter`, `createdAtBefore` ← `CreatedAtBefore`
- **Returns**: `ListSessionsResponse`
- **Result**: `Task<ApiResult<ListSessionsResponse, ListSessionsAmazonEmrSessionApiError>> ListSessionsAmazonEmrSessionApiAsResult(ListSessionsAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSessionsAmazonEmrSessionApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSessionsAmazonEmrSessionApiRequest` | `src/AmazonEmr/Requests/SessionApi/ListSessionsAmazonEmrSessionApiRequest.cs` |
| `ListSessionsResponse` | `src/AmazonEmr/Models/ListSessionsResponse.cs` |
| `ListSessionsAmazonEmrSessionApiError` | `src/AmazonEmr/Errors/ListSessionsAmazonEmrSessionApiError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### StartSession

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartSession(StartSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartSessionError>> StartSessionAsResult(StartSessionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartSessionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSessionRequest` | `src/AmazonEmr/Requests/SessionApi/StartSessionRequest.cs` |
| `XAmzTargetStartSession` | `src/AmazonEmr/Models/Enums/XAmzTargetStartSession.cs` |
| `StartSessionError` | `src/AmazonEmr/Errors/StartSessionError.cs` |

### StartSessionAmazonEmrSessionApi

- **Auth**: `options.Sigv4`
- **Signature**: `StartSessionAmazonEmrSessionApi(StartSessionAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`
- **Returns**: `StartSessionResponse`
- **Result**: `Task<ApiResult<StartSessionResponse, StartSessionAmazonEmrSessionApiError>> StartSessionAmazonEmrSessionApiAsResult(StartSessionAmazonEmrSessionApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartSessionAmazonEmrSessionApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartSessionAmazonEmrSessionApiRequest` | `src/AmazonEmr/Requests/SessionApi/StartSessionAmazonEmrSessionApiRequest.cs` |
| `ApplicationsSessionsRequest` | `src/AmazonEmr/Models/ApplicationsSessionsRequest.cs` |
| `StartSessionResponse` | `src/AmazonEmr/Models/StartSessionResponse.cs` |
| `StartSessionAmazonEmrSessionApiError` | `src/AmazonEmr/Errors/StartSessionAmazonEmrSessionApiError.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonEmr/Models/ServiceQuotaExceededException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonEmr/Models/ConflictException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

### TerminateSession2

- **Auth**: `options.Sigv4`
- **Signature**: `TerminateSession2(TerminateSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ApplicationId`, `SessionId`
- **Returns**: `TerminateSessionResponse`
- **Result**: `Task<ApiResult<TerminateSessionResponse, TerminateSession2Error>> TerminateSession2AsResult(TerminateSession2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TerminateSession2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetEmrServerlessValidationException([NotNullWhen(true)] out EmrServerlessValidationException? value)` [400] · `TryGetEmrServerlessResourceNotFoundException([NotNullWhen(true)] out EmrServerlessResourceNotFoundException? value)` [404] · `TryGetEmrServerlessInternalServerException([NotNullWhen(true)] out EmrServerlessInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TerminateSession2Request` | `src/AmazonEmr/Requests/SessionApi/TerminateSession2Request.cs` |
| `TerminateSessionResponse` | `src/AmazonEmr/Models/TerminateSessionResponse.cs` |
| `TerminateSession2Error` | `src/AmazonEmr/Errors/TerminateSession2Error.cs` |
| `EmrServerlessValidationException` | `src/AmazonEmr/Models/EmrServerlessValidationException.cs` |
| `EmrServerlessResourceNotFoundException` | `src/AmazonEmr/Models/EmrServerlessResourceNotFoundException.cs` |
| `EmrServerlessInternalServerException` | `src/AmazonEmr/Models/EmrServerlessInternalServerException.cs` |

