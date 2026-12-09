<!-- Generated file — do not edit; regenerated with the SDK. -->

# Integrations — operations

Accessor: `client.Integrations` · Source: `src/BrowserUse/Api/Integrations.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AuthorizeIntegrationIntegrationsProviderAuthorizePost

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `AuthorizeIntegrationIntegrationsProviderAuthorizePost(AuthorizeIntegrationIntegrationsProviderAuthorizePostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Provider`
- **Returns**: `IntegrationsAuthorizeResponse`
- **Error**: `ApiException<AuthorizeIntegrationIntegrationsProviderAuthorizePostError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AuthorizeIntegrationIntegrationsProviderAuthorizePostRequest` | `src/BrowserUse/Requests/Integrations/AuthorizeIntegrationIntegrationsProviderAuthorizePostRequest.cs` |
| `IntegrationsAuthorizeResponse` | `src/BrowserUse/Models/IntegrationsAuthorizeResponse.cs` |
| `AuthorizeIntegrationIntegrationsProviderAuthorizePostError` | `src/BrowserUse/Errors/AuthorizeIntegrationIntegrationsProviderAuthorizePostError.cs` |
| `HttpValidationError` | `src/BrowserUse/Models/HttpValidationError.cs` |

### DisconnectIntegrationIntegrationsProviderDelete

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `DisconnectIntegrationIntegrationsProviderDelete(DisconnectIntegrationIntegrationsProviderDeleteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Provider`
- **Returns**: `IntegrationsResponseDisconnectIntegrationIntegrationsProviderDelete`
- **Error**: `ApiException<DisconnectIntegrationIntegrationsProviderDeleteError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisconnectIntegrationIntegrationsProviderDeleteRequest` | `src/BrowserUse/Requests/Integrations/DisconnectIntegrationIntegrationsProviderDeleteRequest.cs` |
| `IntegrationsResponseDisconnectIntegrationIntegrationsProviderDelete` | `src/BrowserUse/Models/IntegrationsResponseDisconnectIntegrationIntegrationsProviderDelete.cs` |
| `DisconnectIntegrationIntegrationsProviderDeleteError` | `src/BrowserUse/Errors/DisconnectIntegrationIntegrationsProviderDeleteError.cs` |
| `HttpValidationError` | `src/BrowserUse/Models/HttpValidationError.cs` |

### GetConnectionStatusIntegrationsProviderStatusGet

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `GetConnectionStatusIntegrationsProviderStatusGet(GetConnectionStatusIntegrationsProviderStatusGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Provider`
- **Returns**: `IntegrationsStatusResponse`
- **Error**: `ApiException<GetConnectionStatusIntegrationsProviderStatusGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetConnectionStatusIntegrationsProviderStatusGetRequest` | `src/BrowserUse/Requests/Integrations/GetConnectionStatusIntegrationsProviderStatusGetRequest.cs` |
| `IntegrationsStatusResponse` | `src/BrowserUse/Models/IntegrationsStatusResponse.cs` |
| `GetConnectionStatusIntegrationsProviderStatusGetError` | `src/BrowserUse/Errors/GetConnectionStatusIntegrationsProviderStatusGetError.cs` |
| `HttpValidationError` | `src/BrowserUse/Models/HttpValidationError.cs` |

### ListCategoriesIntegrationsCategoriesGet

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `ListCategoriesIntegrationsCategoriesGet(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IntegrationsCategoriesResponse`
- **Error**: `ApiException<ListCategoriesIntegrationsCategoriesGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IntegrationsCategoriesResponse` | `src/BrowserUse/Models/IntegrationsCategoriesResponse.cs` |
| `ListCategoriesIntegrationsCategoriesGetError` | `src/BrowserUse/Errors/ListCategoriesIntegrationsCategoriesGetError.cs` |
| `HttpValidationError` | `src/BrowserUse/Models/HttpValidationError.cs` |

### ListIntegrationsIntegrationsGet

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `ListIntegrationsIntegrationsGet(ListIntegrationsIntegrationsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `offset` ← `Offset`, `search` ← `Search`, `popular_only` ← `PopularOnly`, `connected_only` ← `ConnectedOnly`
- **Returns**: `IntegrationsResponse`
- **Error**: `ApiException<ListIntegrationsIntegrationsGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIntegrationsIntegrationsGetRequest` | `src/BrowserUse/Requests/Integrations/ListIntegrationsIntegrationsGetRequest.cs` |
| `IntegrationsResponse` | `src/BrowserUse/Models/IntegrationsResponse.cs` |
| `ListIntegrationsIntegrationsGetError` | `src/BrowserUse/Errors/ListIntegrationsIntegrationsGetError.cs` |
| `HttpValidationError` | `src/BrowserUse/Models/HttpValidationError.cs` |

