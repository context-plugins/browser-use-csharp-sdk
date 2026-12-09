using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using BrowserUse.Core.ErrorResponse;
using BrowserUse.Core.Models;
using BrowserUse.Models;

namespace BrowserUse.Errors;

public sealed class CreateRunRunsPostError : ApiError
{
    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private readonly Optional<RawError> _noContentValue;

    private readonly Optional<Runs402ErrorCreateRunRunsPost> _runs402ErrorCreateRunRunsPostValue;

    private CreateRunRunsPostError(Optional<HttpValidationError> httpValidationErrorValue,
        Optional<RawError> noContentValue,
        Optional<Runs402ErrorCreateRunRunsPost> runs402ErrorCreateRunRunsPostValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _httpValidationErrorValue = httpValidationErrorValue;
        _noContentValue = noContentValue;
        _runs402ErrorCreateRunRunsPostValue = runs402ErrorCreateRunRunsPostValue;
    }

    private static CreateRunRunsPostError AsHttpValidationError(HttpValidationError value) =>
        new(Optional<HttpValidationError>.Some(value), default, default, default);

    private static CreateRunRunsPostError AsNoContent(RawError value) =>
        new(default, Optional<RawError>.Some(value), default, default);

    private static CreateRunRunsPostError AsRuns402ErrorCreateRunRunsPost(Runs402ErrorCreateRunRunsPost value) =>
        new(default, default, Optional<Runs402ErrorCreateRunRunsPost>.Some(value), default);

    private static CreateRunRunsPostError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public bool TryGetRuns402ErrorCreateRunRunsPost([NotNullWhen(true)] out Runs402ErrorCreateRunRunsPost? value) =>
        _runs402ErrorCreateRunRunsPostValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<HttpValidationError, TResult> onHttpValidationError,
        Func<RawError, TResult> onNoContent,
        Func<Runs402ErrorCreateRunRunsPost, TResult> onRuns402ErrorCreateRunRunsPost,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetHttpValidationError(out var httpValidationErrorValue) => onHttpValidationError(
                httpValidationErrorValue),
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRuns402ErrorCreateRunRunsPost(
                out var runs402ErrorCreateRunRunsPostValue) => onRuns402ErrorCreateRunRunsPost(
                runs402ErrorCreateRunRunsPostValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateRunRunsPostError)} holds no value.")
        };

    public void Match(Action<HttpValidationError> onHttpValidationError,
        Action<RawError> onNoContent,
        Action<Runs402ErrorCreateRunRunsPost> onRuns402ErrorCreateRunRunsPost,
        Action<RawError> otherwise)
    {
        if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRuns402ErrorCreateRunRunsPost(
            out var runs402ErrorCreateRunRunsPostValue)) onRuns402ErrorCreateRunRunsPost(
            runs402ErrorCreateRunRunsPostValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateRunRunsPostError)} holds no value.");
    }

    private static Task<CreateRunRunsPostError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 404 or 409 or 429 => response.RawBody().As(AsNoContent),
            402 => response.Json<Runs402ErrorCreateRunRunsPost>().As(AsRuns402ErrorCreateRunRunsPost),
            422 => response.Json<HttpValidationError>().As(AsHttpValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateRunRunsPostError> Response { get; } = new(Create);
}
