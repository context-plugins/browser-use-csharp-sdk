using System;
using System.Diagnostics.CodeAnalysis;
using BrowserUse.Core.Models;

namespace BrowserUse.Core.Exceptions;

public class SdkConnectionException(string message, Exception? innerException = null)
    : SdkException(message, innerException)
{
    [SetsRequiredMembers]
    internal SdkConnectionException(CallContext call, string message, Exception innerException)
        : this(message, innerException)
    {
        Method = call.Method;
        RequestUri = call.RequestUri;
    }
}
