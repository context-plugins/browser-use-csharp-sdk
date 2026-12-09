using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using BrowserUse.Core.ErrorResponse;
using BrowserUse.Core.Models;
using BrowserUse.Models;

namespace BrowserUse.Errors;

public sealed class CreateBrowserSessionBrowsersPostError : ApiError
{
    private readonly Optional<Browsers402ErrorCreateBrowserSessionBrowsersPost> _browsers402ErrorCreateBrowserSessionBrowsersPostValue;

    private readonly Optional<Browsers403ErrorCreateBrowserSessionBrowsersPost> _browsers403ErrorCreateBrowserSessionBrowsersPostValue;

    private readonly Optional<Browsers404ErrorModel> _browsers404ErrorModelValue;

    private readonly Optional<Browsers429ErrorCreateBrowserSessionBrowsersPost> _browsers429ErrorCreateBrowserSessionBrowsersPostValue;

    private readonly Optional<ValidationError> _validationErrorValue;

    private CreateBrowserSessionBrowsersPostError(Optional<Browsers402ErrorCreateBrowserSessionBrowsersPost> browsers402ErrorCreateBrowserSessionBrowsersPostValue,
        Optional<Browsers403ErrorCreateBrowserSessionBrowsersPost> browsers403ErrorCreateBrowserSessionBrowsersPostValue,
        Optional<Browsers404ErrorModel> browsers404ErrorModelValue,
        Optional<Browsers429ErrorCreateBrowserSessionBrowsersPost> browsers429ErrorCreateBrowserSessionBrowsersPostValue,
        Optional<ValidationError> validationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _browsers402ErrorCreateBrowserSessionBrowsersPostValue = browsers402ErrorCreateBrowserSessionBrowsersPostValue;
        _browsers403ErrorCreateBrowserSessionBrowsersPostValue = browsers403ErrorCreateBrowserSessionBrowsersPostValue;
        _browsers404ErrorModelValue = browsers404ErrorModelValue;
        _browsers429ErrorCreateBrowserSessionBrowsersPostValue = browsers429ErrorCreateBrowserSessionBrowsersPostValue;
        _validationErrorValue = validationErrorValue;
    }

    private static CreateBrowserSessionBrowsersPostError AsBrowsers402ErrorCreateBrowserSessionBrowsersPost(Browsers402ErrorCreateBrowserSessionBrowsersPost value) =>
        new(
            Optional<Browsers402ErrorCreateBrowserSessionBrowsersPost>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static CreateBrowserSessionBrowsersPostError AsBrowsers403ErrorCreateBrowserSessionBrowsersPost(Browsers403ErrorCreateBrowserSessionBrowsersPost value) =>
        new(
            default,
            Optional<Browsers403ErrorCreateBrowserSessionBrowsersPost>.Some(value),
            default,
            default,
            default,
            default);

    private static CreateBrowserSessionBrowsersPostError AsBrowsers404ErrorModel(Browsers404ErrorModel value) =>
        new(default, default, Optional<Browsers404ErrorModel>.Some(value), default, default, default);

    private static CreateBrowserSessionBrowsersPostError AsBrowsers429ErrorCreateBrowserSessionBrowsersPost(Browsers429ErrorCreateBrowserSessionBrowsersPost value) =>
        new(
            default,
            default,
            default,
            Optional<Browsers429ErrorCreateBrowserSessionBrowsersPost>.Some(value),
            default,
            default);

    private static CreateBrowserSessionBrowsersPostError AsValidationError(ValidationError value) =>
        new(default, default, default, default, Optional<ValidationError>.Some(value), default);

    private static CreateBrowserSessionBrowsersPostError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBrowsers402ErrorCreateBrowserSessionBrowsersPost([NotNullWhen(true)] out Browsers402ErrorCreateBrowserSessionBrowsersPost? value) =>
        _browsers402ErrorCreateBrowserSessionBrowsersPostValue.TryGetValue(out value);

    public bool TryGetBrowsers403ErrorCreateBrowserSessionBrowsersPost([NotNullWhen(true)] out Browsers403ErrorCreateBrowserSessionBrowsersPost? value) =>
        _browsers403ErrorCreateBrowserSessionBrowsersPostValue.TryGetValue(out value);

    public bool TryGetBrowsers404ErrorModel([NotNullWhen(true)] out Browsers404ErrorModel? value) =>
        _browsers404ErrorModelValue.TryGetValue(out value);

    public bool TryGetBrowsers429ErrorCreateBrowserSessionBrowsersPost([NotNullWhen(true)] out Browsers429ErrorCreateBrowserSessionBrowsersPost? value) =>
        _browsers429ErrorCreateBrowserSessionBrowsersPostValue.TryGetValue(out value);

    public bool TryGetValidationError([NotNullWhen(true)] out ValidationError? value) =>
        _validationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Browsers402ErrorCreateBrowserSessionBrowsersPost, TResult> onBrowsers402ErrorCreateBrowserSessionBrowsersPost,
        Func<Browsers403ErrorCreateBrowserSessionBrowsersPost, TResult> onBrowsers403ErrorCreateBrowserSessionBrowsersPost,
        Func<Browsers404ErrorModel, TResult> onBrowsers404ErrorModel,
        Func<Browsers429ErrorCreateBrowserSessionBrowsersPost, TResult> onBrowsers429ErrorCreateBrowserSessionBrowsersPost,
        Func<ValidationError, TResult> onValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBrowsers402ErrorCreateBrowserSessionBrowsersPost(
                out var browsers402ErrorCreateBrowserSessionBrowsersPostValue) => onBrowsers402ErrorCreateBrowserSessionBrowsersPost(
                browsers402ErrorCreateBrowserSessionBrowsersPostValue),
            _ when TryGetBrowsers403ErrorCreateBrowserSessionBrowsersPost(
                out var browsers403ErrorCreateBrowserSessionBrowsersPostValue) => onBrowsers403ErrorCreateBrowserSessionBrowsersPost(
                browsers403ErrorCreateBrowserSessionBrowsersPostValue),
            _ when TryGetBrowsers404ErrorModel(out var browsers404ErrorModelValue) => onBrowsers404ErrorModel(
                browsers404ErrorModelValue),
            _ when TryGetBrowsers429ErrorCreateBrowserSessionBrowsersPost(
                out var browsers429ErrorCreateBrowserSessionBrowsersPostValue) => onBrowsers429ErrorCreateBrowserSessionBrowsersPost(
                browsers429ErrorCreateBrowserSessionBrowsersPostValue),
            _ when TryGetValidationError(out var validationErrorValue) => onValidationError(validationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateBrowserSessionBrowsersPostError)} holds no value.")
        };

    public void Match(Action<Browsers402ErrorCreateBrowserSessionBrowsersPost> onBrowsers402ErrorCreateBrowserSessionBrowsersPost,
        Action<Browsers403ErrorCreateBrowserSessionBrowsersPost> onBrowsers403ErrorCreateBrowserSessionBrowsersPost,
        Action<Browsers404ErrorModel> onBrowsers404ErrorModel,
        Action<Browsers429ErrorCreateBrowserSessionBrowsersPost> onBrowsers429ErrorCreateBrowserSessionBrowsersPost,
        Action<ValidationError> onValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetBrowsers402ErrorCreateBrowserSessionBrowsersPost(
            out var browsers402ErrorCreateBrowserSessionBrowsersPostValue)) onBrowsers402ErrorCreateBrowserSessionBrowsersPost(
            browsers402ErrorCreateBrowserSessionBrowsersPostValue);
        else if (TryGetBrowsers403ErrorCreateBrowserSessionBrowsersPost(
            out var browsers403ErrorCreateBrowserSessionBrowsersPostValue)) onBrowsers403ErrorCreateBrowserSessionBrowsersPost(
            browsers403ErrorCreateBrowserSessionBrowsersPostValue);
        else if (TryGetBrowsers404ErrorModel(out var browsers404ErrorModelValue)) onBrowsers404ErrorModel(
            browsers404ErrorModelValue);
        else if (TryGetBrowsers429ErrorCreateBrowserSessionBrowsersPost(
            out var browsers429ErrorCreateBrowserSessionBrowsersPostValue)) onBrowsers429ErrorCreateBrowserSessionBrowsersPost(
            browsers429ErrorCreateBrowserSessionBrowsersPostValue);
        else if (TryGetValidationError(out var validationErrorValue)) onValidationError(validationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateBrowserSessionBrowsersPostError)} holds no value.");
    }

    private static Task<CreateBrowserSessionBrowsersPostError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Browsers402ErrorCreateBrowserSessionBrowsersPost>().As(
                AsBrowsers402ErrorCreateBrowserSessionBrowsersPost),
            403 => response.Json<Browsers403ErrorCreateBrowserSessionBrowsersPost>().As(
                AsBrowsers403ErrorCreateBrowserSessionBrowsersPost),
            404 => response.Json<Browsers404ErrorModel>().As(AsBrowsers404ErrorModel),
            422 => response.Json<ValidationError>().As(AsValidationError),
            429 => response.Json<Browsers429ErrorCreateBrowserSessionBrowsersPost>().As(
                AsBrowsers429ErrorCreateBrowserSessionBrowsersPost),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateBrowserSessionBrowsersPostError> Response { get; } = new(Create);
}
