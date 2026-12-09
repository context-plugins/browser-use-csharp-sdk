using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using BrowserUse.Core.ErrorResponse;
using BrowserUse.Core.Models;
using BrowserUse.Models;

namespace BrowserUse.Errors;

public sealed class CreateProfileProfilesPostError : ApiError
{
    private readonly Optional<Profiles402ErrorCreateProfileProfilesPost> _profiles402ErrorCreateProfileProfilesPostValue;

    private readonly Optional<ValidationError> _validationErrorValue;

    private CreateProfileProfilesPostError(Optional<Profiles402ErrorCreateProfileProfilesPost> profiles402ErrorCreateProfileProfilesPostValue,
        Optional<ValidationError> validationErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _profiles402ErrorCreateProfileProfilesPostValue = profiles402ErrorCreateProfileProfilesPostValue;
        _validationErrorValue = validationErrorValue;
    }

    private static CreateProfileProfilesPostError AsProfiles402ErrorCreateProfileProfilesPost(Profiles402ErrorCreateProfileProfilesPost value) =>
        new(Optional<Profiles402ErrorCreateProfileProfilesPost>.Some(value), default, default);

    private static CreateProfileProfilesPostError AsValidationError(ValidationError value) =>
        new(default, Optional<ValidationError>.Some(value), default);

    private static CreateProfileProfilesPostError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetProfiles402ErrorCreateProfileProfilesPost([NotNullWhen(true)] out Profiles402ErrorCreateProfileProfilesPost? value) =>
        _profiles402ErrorCreateProfileProfilesPostValue.TryGetValue(out value);

    public bool TryGetValidationError([NotNullWhen(true)] out ValidationError? value) =>
        _validationErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Profiles402ErrorCreateProfileProfilesPost, TResult> onProfiles402ErrorCreateProfileProfilesPost,
        Func<ValidationError, TResult> onValidationError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetProfiles402ErrorCreateProfileProfilesPost(
                out var profiles402ErrorCreateProfileProfilesPostValue) => onProfiles402ErrorCreateProfileProfilesPost(
                profiles402ErrorCreateProfileProfilesPostValue),
            _ when TryGetValidationError(out var validationErrorValue) => onValidationError(validationErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateProfileProfilesPostError)} holds no value.")
        };

    public void Match(Action<Profiles402ErrorCreateProfileProfilesPost> onProfiles402ErrorCreateProfileProfilesPost,
        Action<ValidationError> onValidationError,
        Action<RawError> otherwise)
    {
        if (TryGetProfiles402ErrorCreateProfileProfilesPost(
            out var profiles402ErrorCreateProfileProfilesPostValue)) onProfiles402ErrorCreateProfileProfilesPost(
            profiles402ErrorCreateProfileProfilesPostValue);
        else if (TryGetValidationError(out var validationErrorValue)) onValidationError(validationErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateProfileProfilesPostError)} holds no value.");
    }

    private static Task<CreateProfileProfilesPostError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Profiles402ErrorCreateProfileProfilesPost>().As(
                AsProfiles402ErrorCreateProfileProfilesPost),
            422 => response.Json<ValidationError>().As(AsValidationError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateProfileProfilesPostError> Response { get; } = new(Create);
}
