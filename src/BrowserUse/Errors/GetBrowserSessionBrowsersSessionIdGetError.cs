using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using BrowserUse.Core.ErrorResponse;
using BrowserUse.Core.Models;
using BrowserUse.Models;

namespace BrowserUse.Errors;

public sealed class GetBrowserSessionBrowsersSessionIdGetError : ApiError
{
    private readonly Optional<Browsers404ErrorModel> _browsers404ErrorModelValue;

    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private GetBrowserSessionBrowsersSessionIdGetError(Optional<Browsers404ErrorModel> browsers404ErrorModelValue,
        Optional<HttpValidationError> httpValidationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _browsers404ErrorModelValue = browsers404ErrorModelValue;
        _httpValidationErrorValue = httpValidationErrorValue;
    }

    private static GetBrowserSessionBrowsersSessionIdGetError AsBrowsers404ErrorModel(Browsers404ErrorModel value) =>
        new(Optional<Browsers404ErrorModel>.Some(value), default, default);

    private static GetBrowserSessionBrowsersSessionIdGetError AsHttpValidationError(HttpValidationError value) =>
        new(default, Optional<HttpValidationError>.Some(value), default);

    private static GetBrowserSessionBrowsersSessionIdGetError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetBrowsers404ErrorModel([NotNullWhen(true)] out Browsers404ErrorModel? value) =>
        _browsers404ErrorModelValue.TryGetValue(out value);

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Browsers404ErrorModel, TResult> onBrowsers404ErrorModel,
        Func<HttpValidationError, TResult> onHttpValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBrowsers404ErrorModel(out var browsers404ErrorModelValue) => onBrowsers404ErrorModel(
                browsers404ErrorModelValue),
            _ when TryGetHttpValidationError(out var httpValidationErrorValue) => onHttpValidationError(
                httpValidationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetBrowserSessionBrowsersSessionIdGetError)} holds no value.")
        };

    public void Match(Action<Browsers404ErrorModel> onBrowsers404ErrorModel,
        Action<HttpValidationError> onHttpValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetBrowsers404ErrorModel(out var browsers404ErrorModelValue)) onBrowsers404ErrorModel(
            browsers404ErrorModelValue);
        else if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetBrowserSessionBrowsersSessionIdGetError)} holds no value.");
    }

    private static Task<GetBrowserSessionBrowsersSessionIdGetError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Browsers404ErrorModel>().As(AsBrowsers404ErrorModel),
            422 => response.Json<HttpValidationError>().As(AsHttpValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetBrowserSessionBrowsersSessionIdGetError> Response { get; } = new(Create);
}
