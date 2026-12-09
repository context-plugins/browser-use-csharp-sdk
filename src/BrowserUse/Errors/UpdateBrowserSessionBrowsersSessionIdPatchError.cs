using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using BrowserUse.Core.ErrorResponse;
using BrowserUse.Core.Models;
using BrowserUse.Models;

namespace BrowserUse.Errors;

public sealed class UpdateBrowserSessionBrowsersSessionIdPatchError : ApiError
{
    private readonly Optional<Browsers404ErrorModel> _browsers404ErrorModelValue;

    private readonly Optional<ValidationError> _validationErrorValue;

    private UpdateBrowserSessionBrowsersSessionIdPatchError(Optional<Browsers404ErrorModel> browsers404ErrorModelValue,
        Optional<ValidationError> validationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _browsers404ErrorModelValue = browsers404ErrorModelValue;
        _validationErrorValue = validationErrorValue;
    }

    private static UpdateBrowserSessionBrowsersSessionIdPatchError AsBrowsers404ErrorModel(Browsers404ErrorModel value) =>
        new(Optional<Browsers404ErrorModel>.Some(value), default, default);

    private static UpdateBrowserSessionBrowsersSessionIdPatchError AsValidationError(ValidationError value) =>
        new(default, Optional<ValidationError>.Some(value), default);

    private static UpdateBrowserSessionBrowsersSessionIdPatchError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetBrowsers404ErrorModel([NotNullWhen(true)] out Browsers404ErrorModel? value) =>
        _browsers404ErrorModelValue.TryGetValue(out value);

    public bool TryGetValidationError([NotNullWhen(true)] out ValidationError? value) =>
        _validationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Browsers404ErrorModel, TResult> onBrowsers404ErrorModel,
        Func<ValidationError, TResult> onValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBrowsers404ErrorModel(out var browsers404ErrorModelValue) => onBrowsers404ErrorModel(
                browsers404ErrorModelValue),
            _ when TryGetValidationError(out var validationErrorValue) => onValidationError(validationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(UpdateBrowserSessionBrowsersSessionIdPatchError)} holds no value.")
        };

    public void Match(Action<Browsers404ErrorModel> onBrowsers404ErrorModel,
        Action<ValidationError> onValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetBrowsers404ErrorModel(out var browsers404ErrorModelValue)) onBrowsers404ErrorModel(
            browsers404ErrorModelValue);
        else if (TryGetValidationError(out var validationErrorValue)) onValidationError(validationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(UpdateBrowserSessionBrowsersSessionIdPatchError)} holds no value.");
    }

    private static Task<UpdateBrowserSessionBrowsersSessionIdPatchError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Browsers404ErrorModel>().As(AsBrowsers404ErrorModel),
            422 => response.Json<ValidationError>().As(AsValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateBrowserSessionBrowsersSessionIdPatchError> Response { get; } = new(Create);
}
