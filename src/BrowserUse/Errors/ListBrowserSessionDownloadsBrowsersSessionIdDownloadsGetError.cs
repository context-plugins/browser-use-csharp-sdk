using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using BrowserUse.Core.ErrorResponse;
using BrowserUse.Core.Models;
using BrowserUse.Models;

namespace BrowserUse.Errors;

public sealed class ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError : ApiError
{
    private readonly Optional<BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet> _browsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetValue;

    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError(Optional<BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet> browsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetValue,
        Optional<HttpValidationError> httpValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _browsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetValue =
            browsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetValue;
        _httpValidationErrorValue = httpValidationErrorValue;
    }

    private static ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError AsBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet(BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet value) =>
        new(
            Optional<BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet>.Some(value),
            default,
            default);

    private static ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError AsHttpValidationError(HttpValidationError value) =>
        new(default, Optional<HttpValidationError>.Some(value), default);

    private static ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet([NotNullWhen(true)] out BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet? value) =>
        _browsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetValue.TryGetValue(out value);

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet, TResult> onBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet,
        Func<HttpValidationError, TResult> onHttpValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet(
                out var browsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetValue) => onBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet(
                browsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetValue),
            _ when TryGetHttpValidationError(out var httpValidationErrorValue) => onHttpValidationError(
                httpValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError)} holds no value.")
        };

    public void Match(Action<BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet> onBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet,
        Action<HttpValidationError> onHttpValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet(
            out var browsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetValue)) onBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet(
            browsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetValue);
        else if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError)} holds no value.");
    }

    private static Task<ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<BrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet>().As(
                AsBrowsersDownloads404ErrorListBrowserSessionDownloadsBrowsersSessionIdDownloadsGet),
            422 => response.Json<HttpValidationError>().As(AsHttpValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListBrowserSessionDownloadsBrowsersSessionIdDownloadsGetError> Response { get; } = new(
        Create);
}
