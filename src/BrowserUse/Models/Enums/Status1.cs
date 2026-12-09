using System;
using System.Text.Json.Serialization;
using BrowserUse.Core.Enum;

namespace BrowserUse.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status1>))]
public sealed class Status1 : OpenStringEnum<Status1>
{
    private Status1(string value) : base(value)
    {
    }

    public static readonly Status1 Pending = new("pending");

    public static readonly Status1 Dispatching = new("dispatching");

    public static readonly Status1 Consumed = new("consumed");

    public static readonly Status1 Cancelled = new("cancelled");

    public static readonly Status1 Superseded = new("superseded");

    public static readonly Status1 Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onDispatching,
        Func<TResult> onConsumed,
        Func<TResult> onCancelled,
        Func<TResult> onSuperseded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Dispatching => onDispatching(),
            _ when this == Consumed => onConsumed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Superseded => onSuperseded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onDispatching,
        Action onConsumed,
        Action onCancelled,
        Action onSuperseded,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Dispatching) onDispatching();
        else if (this == Consumed) onConsumed();
        else if (this == Cancelled) onCancelled();
        else if (this == Superseded) onSuperseded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
