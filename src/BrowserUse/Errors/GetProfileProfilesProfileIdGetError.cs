using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using BrowserUse.Core.ErrorResponse;
using BrowserUse.Core.Models;
using BrowserUse.Models;

namespace BrowserUse.Errors;

public sealed class GetProfileProfilesProfileIdGetError : ApiError
{
    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private readonly Optional<Profiles404ErrorModel> _profiles404ErrorModelValue;

    private GetProfileProfilesProfileIdGetError(Optional<HttpValidationError> httpValidationErrorValue,
        Optional<Profiles404ErrorModel> profiles404ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _httpValidationErrorValue = httpValidationErrorValue;
        _profiles404ErrorModelValue = profiles404ErrorModelValue;
    }

    private static GetProfileProfilesProfileIdGetError AsHttpValidationError(HttpValidationError value) =>
        new(Optional<HttpValidationError>.Some(value), default, default);

    private static GetProfileProfilesProfileIdGetError AsProfiles404ErrorModel(Profiles404ErrorModel value) =>
        new(default, Optional<Profiles404ErrorModel>.Some(value), default);

    private static GetProfileProfilesProfileIdGetError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public bool TryGetProfiles404ErrorModel([NotNullWhen(true)] out Profiles404ErrorModel? value) =>
        _profiles404ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<HttpValidationError, TResult> onHttpValidationError,
        Func<Profiles404ErrorModel, TResult> onProfiles404ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetHttpValidationError(out var httpValidationErrorValue) => onHttpValidationError(
                httpValidationErrorValue),
            _ when TryGetProfiles404ErrorModel(out var profiles404ErrorModelValue) => onProfiles404ErrorModel(
                profiles404ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetProfileProfilesProfileIdGetError)} holds no value.")
        };

    public void Match(Action<HttpValidationError> onHttpValidationError,
        Action<Profiles404ErrorModel> onProfiles404ErrorModel,
        Action<RawError> otherwise)
    {
        if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetProfiles404ErrorModel(out var profiles404ErrorModelValue)) onProfiles404ErrorModel(
            profiles404ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetProfileProfilesProfileIdGetError)} holds no value.");
    }

    private static Task<GetProfileProfilesProfileIdGetError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<Profiles404ErrorModel>().As(AsProfiles404ErrorModel),
            422 => response.Json<HttpValidationError>().As(AsHttpValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetProfileProfilesProfileIdGetError> Response { get; } = new(Create);
}
