using System;

namespace BrowserUse.Requests.Runs;

/// <summary>
/// The inputs of the ListRunsRunsGet operation.
/// </summary>
public sealed record ListRunsRunsGetRequest
{
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Keyset cursor from a prior response.
    /// </summary>
    public string? Cursor { get; init; }

    public Guid? SessionId { get; init; }
}
