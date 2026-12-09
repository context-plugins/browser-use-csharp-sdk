using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BrowserUse.Core;
using BrowserUse.Core.Exceptions;
using BrowserUse.Core.Models;
using BrowserUse.Core.Request;
using BrowserUse.Core.Response;
using BrowserUse.Errors;
using BrowserUse.Models;
using BrowserUse.Requests.Browsers;

namespace BrowserUse.Api;

public sealed class Browsers
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Browsers(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// create_browser_session_browsers_post
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrowsersResponseCreateBrowserSessionBrowsersPost"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateBrowserSessionBrowsersPostError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a new browser session.
    /// <para>
    /// <b>Pricing:</b> Browser sessions are charged at $0.02/hour for all users.
    /// </para>
    /// <para>
    /// The full rate is charged upfront when the session starts.
    /// When you stop the session, any unused time is automatically refunded proportionally.
    /// </para>
    /// <para>
    /// Billing is rounded up to the minute (minimum 1 minute).
    /// For example, if you stop a session after 30 minutes, you'll be refunded half the charged amount.
    /// </para>
    /// <para>
    /// <b>Session Limits:</b>
    /// - All users: Up to 4 hours per session
    /// </para>
    /// </remarks>
    public Task<BrowsersResponseCreateBrowserSessionBrowsersPost> CreateBrowserSessionBrowsersPost(CreateBrowserSessionBrowsersPostRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/browsers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BrowsersResponseCreateBrowserSessionBrowsersPost>(),
            CreateBrowserSessionBrowsersPostError.Response,
            _auth.ApiKeyHeader,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// get_browser_session_browsers__session_id__get
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrowsersResponseWithId"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetBrowserSessionBrowsersSessionIdGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get detailed browser session information including status and URLs.
    /// </remarks>
    public Task<BrowsersResponseWithId> GetBrowserSessionBrowsersSessionIdGet(GetBrowserSessionBrowsersSessionIdGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/browsers/{session_id}"),
            [new TemplateParam("session_id", request.SessionId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BrowsersResponseWithId>(),
            GetBrowserSessionBrowsersSessionIdGetError.Response,
            _auth.ApiKeyHeader,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// list_browser_session_downloads_browsers__session_id__downloads_get
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrowsersDownloadsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List files the browser downloaded to S3 during the session.
    /// <para>
    /// Pass ``includeUrls=true`` to receive presigned download URLs (15 min expiry) inline.
    /// Files are stored at ``downloads/projects/{project_id}/sessions/{session_id}/`` in
    /// the private bucket.
    /// </para>
    /// </remarks>
    public Task<BrowsersDownloadsResponse> ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet(ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/browsers/{session_id}/downloads"),
            [new TemplateParam("session_id", request.SessionId)],
            [
                new Param("limit", request.Limit),
                new Param("cursor", request.Cursor),
                new Param("includeUrls", request.IncludeUrls),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BrowsersDownloadsResponse>(),
            ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError.Response,
            _auth.ApiKeyHeader,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// list_browser_sessions_browsers_get
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrowsersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListBrowserSessionsBrowsersGetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get paginated list of browser sessions with optional status filtering.
    /// <para>
    /// List responses intentionally omit per-session presigned recording URLs
    /// (<c>recording_url</c> is always <c>null</c> here). Each recording URL requires a
    /// synchronous boto3 SigV4 signing call (plus an S3 HEAD) that holds the GIL
    /// and blocks the event loop. With page_size up to the max this CPU-pegs the
    /// worker and starves the DB pool, cascading into pool exhaustion across the
    /// fleet. Clients should fetch the recording URL on demand via
    /// <c>GET /api/v2/browsers/{id}</c>, which signs exactly one URL for a single
    /// session. Mirrors the v3 sessions list fix (ENG-4904, PR #4621).
    /// </para>
    /// </remarks>
    public Task<BrowsersResponse> ListBrowserSessionsBrowsersGet(ListBrowserSessionsBrowsersGetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/browsers"),
            [],
            [
                new Param("metadata", request.Metadata),
                new Param("pageSize", request.PageSize),
                new Param("pageNumber", request.PageNumber),
                new Param("filterBy", request.FilterBy),
                new Param("agentSessionId", request.AgentSessionId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BrowsersResponse>(),
            ListBrowserSessionsBrowsersGetError.Response,
            _auth.ApiKeyHeader,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// update_browser_session_browsers__session_id__patch
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BrowsersResponseWithId"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateBrowserSessionBrowsersSessionIdPatchError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stop a browser session.
    /// <para>
    /// <b>Refund:</b> When you stop a session, unused time is automatically refunded.
    /// If the session ran for less than 1 hour, you'll receive a proportional refund.
    /// Billing is ceil to the nearest minute (minimum 1 minute).
    /// </para>
    /// </remarks>
    public Task<BrowsersResponseWithId> UpdateBrowserSessionBrowsersSessionIdPatch(UpdateBrowserSessionBrowsersSessionIdPatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/browsers/{session_id}"),
            [new TemplateParam("session_id", request.SessionId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<BrowsersResponseWithId>(),
            UpdateBrowserSessionBrowsersSessionIdPatchError.Response,
            _auth.ApiKeyHeader,
            requestOptions,
            cancellationToken);
}
