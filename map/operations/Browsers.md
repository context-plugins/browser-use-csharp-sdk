<!-- Generated file — do not edit; regenerated with the SDK. -->

# Browsers — operations

Accessor: `client.Browsers` · Source: `src/BrowserUse/Api/Browsers.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateBrowserSessionBrowsersPost

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `CreateBrowserSessionBrowsersPost(CreateBrowserSessionBrowsersPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `BrowsersResponseCreateBrowserSessionBrowsersPost`
- **Error**: `ApiException<CreateBrowserSessionBrowsersPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetBrowsers402ErrorCreateBrowserSessionBrowsersPost([NotNullWhen(true)] out Browsers402ErrorCreateBrowserSessionBrowsersPost? value)` [402] · `TryGetBrowsers403ErrorCreateBrowserSessionBrowsersPost([NotNullWhen(true)] out Browsers403ErrorCreateBrowserSessionBrowsersPost? value)` [403] · `TryGetBrowsers404ErrorModel([NotNullWhen(true)] out Browsers404ErrorModel? value)` [404] · `TryGetValidationError([NotNullWhen(true)] out ValidationError? value)` [422] · `TryGetBrowsers429ErrorCreateBrowserSessionBrowsersPost([NotNullWhen(true)] out Browsers429ErrorCreateBrowserSessionBrowsersPost? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBrowserSessionBrowsersPostRequest` | `src/BrowserUse/Requests/Browsers/CreateBrowserSessionBrowsersPostRequest.cs` |
| `CreateBrowserSessionRequest` | `src/BrowserUse/Models/CreateBrowserSessionRequest.cs` |
| `BrowsersResponseCreateBrowserSessionBrowsersPost` | `src/BrowserUse/Models/BrowsersResponseCreateBrowserSessionBrowsersPost.cs` |
| `CreateBrowserSessionBrowsersPostError` | `src/BrowserUse/Errors/CreateBrowserSessionBrowsersPostError.cs` |
| `Browsers402ErrorCreateBrowserSessionBrowsersPost` | `src/BrowserUse/Models/Browsers402ErrorCreateBrowserSessionBrowsersPost.cs` |
| `Browsers403ErrorCreateBrowserSessionBrowsersPost` | `src/BrowserUse/Models/Browsers403ErrorCreateBrowserSessionBrowsersPost.cs` |
| `Browsers404ErrorModel` | `src/BrowserUse/Models/Browsers404ErrorModel.cs` |
| `ValidationError` | `src/BrowserUse/Models/ValidationError.cs` |
| `Browsers429ErrorCreateBrowserSessionBrowsersPost` | `src/BrowserUse/Models/Browsers429ErrorCreateBrowserSessionBrowsersPost.cs` |

### GetBrowserSessionBrowsersSessionIdGet

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `GetBrowserSessionBrowsersSessionIdGet(GetBrowserSessionBrowsersSessionIdGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`
- **Returns**: `BrowsersResponseWithId`
- **Error**: `ApiException<GetBrowserSessionBrowsersSessionIdGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBrowsers404ErrorModel([NotNullWhen(true)] out Browsers404ErrorModel? value)` [404] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetBrowserSessionBrowsersSessionIdGetRequest` | `src/BrowserUse/Requests/Browsers/GetBrowserSessionBrowsersSessionIdGetRequest.cs` |
| `BrowsersResponseWithId` | `src/BrowserUse/Models/BrowsersResponseWithId.cs` |
| `GetBrowserSessionBrowsersSessionIdGetError` | `src/BrowserUse/Errors/GetBrowserSessionBrowsersSessionIdGetError.cs` |
| `Browsers404ErrorModel` | `src/BrowserUse/Models/Browsers404ErrorModel.cs` |
| `HttpValidationError` | `src/BrowserUse/Models/HttpValidationError.cs` |

### ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet(ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`, `includeUrls` ← `IncludeUrls`
- **Returns**: `BrowsersDownloadsResponse`
- **Error**: `ApiException<ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet([NotNullWhen(true)] out BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet? value)` [404] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetRequest` | `src/BrowserUse/Requests/Browsers/ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetRequest.cs` |
| `BrowsersDownloadsResponse` | `src/BrowserUse/Models/BrowsersDownloadsResponse.cs` |
| `ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError` | `src/BrowserUse/Errors/ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError.cs` |
| `BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet` | `src/BrowserUse/Models/BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet.cs` |
| `HttpValidationError` | `src/BrowserUse/Models/HttpValidationError.cs` |

### ListBrowserSessionsBrowsersGet

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `ListBrowserSessionsBrowsersGet(ListBrowserSessionsBrowsersGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `metadata` ← `Metadata`, `pageSize` ← `PageSize`, `pageNumber` ← `PageNumber`, `filterBy` ← `FilterBy`, `agentSessionId` ← `AgentSessionId`
- **Returns**: `BrowsersResponse`
- **Error**: `ApiException<ListBrowserSessionsBrowsersGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListBrowserSessionsBrowsersGetRequest` | `src/BrowserUse/Requests/Browsers/ListBrowserSessionsBrowsersGetRequest.cs` |
| `BrowserSessionStatus` | `src/BrowserUse/Models/Enums/BrowserSessionStatus.cs` |
| `BrowsersResponse` | `src/BrowserUse/Models/BrowsersResponse.cs` |
| `ListBrowserSessionsBrowsersGetError` | `src/BrowserUse/Errors/ListBrowserSessionsBrowsersGetError.cs` |
| `HttpValidationError` | `src/BrowserUse/Models/HttpValidationError.cs` |

### UpdateBrowserSessionBrowsersSessionIdPatch

- **Auth**: `options.ApiKeyHeader`
- **Signature**: `UpdateBrowserSessionBrowsersSessionIdPatch(UpdateBrowserSessionBrowsersSessionIdPatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SessionId`, `Body`
- **Returns**: `BrowsersResponseWithId`
- **Error**: `ApiException<UpdateBrowserSessionBrowsersSessionIdPatchError>` — **Case A (typed)**
- **Error accessors**: `TryGetBrowsers404ErrorModel([NotNullWhen(true)] out Browsers404ErrorModel? value)` [404] · `TryGetValidationError([NotNullWhen(true)] out ValidationError? value)` [422] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateBrowserSessionBrowsersSessionIdPatchRequest` | `src/BrowserUse/Requests/Browsers/UpdateBrowserSessionBrowsersSessionIdPatchRequest.cs` |
| `UpdateBrowserSessionRequest` | `src/BrowserUse/Models/UpdateBrowserSessionRequest.cs` |
| `BrowsersResponseWithId` | `src/BrowserUse/Models/BrowsersResponseWithId.cs` |
| `UpdateBrowserSessionBrowsersSessionIdPatchError` | `src/BrowserUse/Errors/UpdateBrowserSessionBrowsersSessionIdPatchError.cs` |
| `Browsers404ErrorModel` | `src/BrowserUse/Models/Browsers404ErrorModel.cs` |
| `ValidationError` | `src/BrowserUse/Models/ValidationError.cs` |

