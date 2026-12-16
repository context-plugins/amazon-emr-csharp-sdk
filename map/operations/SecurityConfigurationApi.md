<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecurityConfigurationApi — operations

Accessor: `client.SecurityConfigurationApi` · Source: `src/AmazonEmr/Api/SecurityConfigurationApi.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSecurityConfiguration

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateSecurityConfiguration(CreateSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateSecurityConfigurationError>> CreateSecurityConfigurationAsResult(CreateSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSecurityConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSecurityConfigurationRequest` | `src/AmazonEmr/Requests/SecurityConfigurationApi/CreateSecurityConfigurationRequest.cs` |
| `XAmzTargetAmazonEmrSecurityConfigurationApi` | `src/AmazonEmr/Models/Enums/XAmzTargetAmazonEmrSecurityConfigurationApi.cs` |
| `CreateSecurityConfigurationError` | `src/AmazonEmr/Errors/CreateSecurityConfigurationError.cs` |

### CreateSecurityConfigurationAmazonEmrSecurityConfigurationApi

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateSecurityConfigurationAmazonEmrSecurityConfigurationApi(CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSecurityConfigurationResponse`
- **Result**: `Task<ApiResult<CreateSecurityConfigurationResponse, CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError>> CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiAsResult(CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest` | `src/AmazonEmr/Requests/SecurityConfigurationApi/CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest.cs` |
| `SecurityconfigurationsRequest` | `src/AmazonEmr/Models/SecurityconfigurationsRequest.cs` |
| `CreateSecurityConfigurationResponse` | `src/AmazonEmr/Models/CreateSecurityConfigurationResponse.cs` |
| `CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError` | `src/AmazonEmr/Errors/CreateSecurityConfigurationAmazonEmrSecurityConfigurationApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### DeleteSecurityConfiguration

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSecurityConfiguration(DeleteSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSecurityConfigurationError>> DeleteSecurityConfigurationAsResult(DeleteSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSecurityConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSecurityConfigurationRequest` | `src/AmazonEmr/Requests/SecurityConfigurationApi/DeleteSecurityConfigurationRequest.cs` |
| `XAmzTargetDeleteSecurityConfiguration` | `src/AmazonEmr/Models/Enums/XAmzTargetDeleteSecurityConfiguration.cs` |
| `DeleteSecurityConfigurationError` | `src/AmazonEmr/Errors/DeleteSecurityConfigurationError.cs` |

### DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApi

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApi(DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DeleteSecurityConfigurationResponse`
- **Result**: `Task<ApiResult<DeleteSecurityConfigurationResponse, DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiError>> DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiAsResult(DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest` | `src/AmazonEmr/Requests/SecurityConfigurationApi/DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest.cs` |
| `DeleteSecurityConfigurationResponse` | `src/AmazonEmr/Models/DeleteSecurityConfigurationResponse.cs` |
| `DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiError` | `src/AmazonEmr/Errors/DeleteSecurityConfigurationAmazonEmrSecurityConfigurationApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### DescribeSecurityConfiguration

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSecurityConfiguration(DescribeSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeSecurityConfigurationError>> DescribeSecurityConfigurationAsResult(DescribeSecurityConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSecurityConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSecurityConfigurationRequest` | `src/AmazonEmr/Requests/SecurityConfigurationApi/DescribeSecurityConfigurationRequest.cs` |
| `XAmzTargetDescribeSecurityConfiguration` | `src/AmazonEmr/Models/Enums/XAmzTargetDescribeSecurityConfiguration.cs` |
| `DescribeSecurityConfigurationError` | `src/AmazonEmr/Errors/DescribeSecurityConfigurationError.cs` |

### DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApi

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApi(DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DescribeSecurityConfigurationResponse`
- **Result**: `Task<ApiResult<DescribeSecurityConfigurationResponse, DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError>> DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiAsResult(DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest` | `src/AmazonEmr/Requests/SecurityConfigurationApi/DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiRequest.cs` |
| `DescribeSecurityConfigurationResponse` | `src/AmazonEmr/Models/DescribeSecurityConfigurationResponse.cs` |
| `DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError` | `src/AmazonEmr/Errors/DescribeSecurityConfigurationAmazonEmrSecurityConfigurationApiError.cs` |
| `ResourceNotFoundException` | `src/AmazonEmr/Models/ResourceNotFoundException.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

### ListSecurityConfigurations

- **Server group**: `DefaultAmazonEmrAutoTerminationPolicyApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityConfigurations(ListSecurityConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSecurityConfigurationsError>> ListSecurityConfigurationsAsResult(ListSecurityConfigurationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityConfigurationsRequest` | `src/AmazonEmr/Requests/SecurityConfigurationApi/ListSecurityConfigurationsRequest.cs` |
| `XAmzTargetListSecurityConfigurations` | `src/AmazonEmr/Models/Enums/XAmzTargetListSecurityConfigurations.cs` |
| `ListSecurityConfigurationsError` | `src/AmazonEmr/Errors/ListSecurityConfigurationsError.cs` |

### ListSecurityConfigurationsAmazonEmrSecurityConfigurationApi

- **Server group**: `DefaultAmazonEmrEndpointsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSecurityConfigurationsAmazonEmrSecurityConfigurationApi(ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `createdAfter` ← `CreatedAfter`, `createdBefore` ← `CreatedBefore`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListSecurityConfigurationsResponse`
- **Result**: `Task<ApiResult<ListSecurityConfigurationsResponse, ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiError>> ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiAsResult(ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetEmrContainersInternalServerException([NotNullWhen(true)] out EmrContainersInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest` | `src/AmazonEmr/Requests/SecurityConfigurationApi/ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiRequest.cs` |
| `ListSecurityConfigurationsResponse` | `src/AmazonEmr/Models/ListSecurityConfigurationsResponse.cs` |
| `ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiError` | `src/AmazonEmr/Errors/ListSecurityConfigurationsAmazonEmrSecurityConfigurationApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonEmr/Models/ValidationExceptionModel.cs` |
| `EmrContainersInternalServerException` | `src/AmazonEmr/Models/EmrContainersInternalServerException.cs` |

