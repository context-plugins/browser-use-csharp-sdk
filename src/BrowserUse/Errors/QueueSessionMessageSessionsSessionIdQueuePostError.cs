using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using BrowserUse.Core.ErrorResponse;
using BrowserUse.Core.Models;
using BrowserUse.Models;

namespace BrowserUse.Errors;

public sealed class QueueSessionMessageSessionsSessionIdQueuePostError : ApiError
{
    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<SessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost> _sessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePostValue;

    private QueueSessionMessageSessionsSessionIdQueuePostError(Optional<HttpValidationError> httpValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<SessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost> sessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePostValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _httpValidationErrorValue = httpValidationErrorValue;
        _noContentValue = noContentValue;
        _sessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePostValue =
            sessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePostValue;
    }

    private static QueueSessionMessageSessionsSessionIdQueuePostError AsHttpValidationError(HttpValidationError value) =>
        new(Optional<HttpValidationError>.Some(value), default, default, default);

    private static QueueSessionMessageSessionsSessionIdQueuePostError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static QueueSessionMessageSessionsSessionIdQueuePostError AsSessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost(SessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost value) =>
        new(
            default,
            default,
            Optional<SessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost>.Some(value),
            default);

    private static QueueSessionMessageSessionsSessionIdQueuePostError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetSessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost([NotNullWhen(true)] out SessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost? value) =>
        _sessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePostValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<HttpValidationError, TResult> onHttpValidationError,
        Func<RawError, TResult> onNoContent,
        Func<SessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost, TResult> onSessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetHttpValidationError(out var httpValidationErrorValue) => onHttpValidationError(
                httpValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetSessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost(
                out var sessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePostValue) => onSessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost(
                sessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePostValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(QueueSessionMessageSessionsSessionIdQueuePostError)} holds no value.")
        };

    public void Match(Action<HttpValidationError> onHttpValidationError,
        Action<RawError> onNoContent,
        Action<SessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost> onSessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost,
        Action<RawError> otherwise)
    {
        if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetSessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost(
            out var sessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePostValue)) onSessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost(
            sessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePostValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(QueueSessionMessageSessionsSessionIdQueuePostError)} holds no value.");
    }

    private static Task<QueueSessionMessageSessionsSessionIdQueuePostError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<SessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost>().As(
                AsSessionsQueue402ErrorQueueSessionMessageSessionsSessionIdQueuePost),
            403 or 404 or 429 => response.RawBody().As(AsNoContent),
            422 => response.Json<HttpValidationError>().As(AsHttpValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<QueueSessionMessageSessionsSessionIdQueuePostError> Response { get; } = new(
        Create);
}
