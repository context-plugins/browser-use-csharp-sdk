using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using BrowserUse.Core.Extensions;
using BrowserUse.Core.Models;
using BrowserUse.Models.Enums;

namespace BrowserUse.Models;

public record RunSummary
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("task")]
    public required string Task
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("model")]
    public required string Model
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelParams")]
    public IReadOnlyDictionary<string, JsonElement>? ModelParams
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("contextLimit")]
    public required int ContextLimit { get; init; }

    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("result")]
    public required string Result
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("output")]
    public JsonElement? Output { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputSchema")]
    public IReadOnlyDictionary<string, JsonElement>? OutputSchema
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("error")]
    public required string Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sessionId")]
    public required Guid SessionId { get; init; }

    [JsonPropertyName("workspaceId")]
    public required Guid WorkspaceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachedFileIds")]
    public IReadOnlyList<Guid>? AttachedFileIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("judgement")]
    public IReadOnlyDictionary<string, JsonElement>? Judgement
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("totalInputTokens")]
    public required int TotalInputTokens { get; init; }

    [JsonPropertyName("totalOutputTokens")]
    public required int TotalOutputTokens { get; init; }

    [JsonPropertyName("totalCostUsd")]
    public required string TotalCostUsd
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RunSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Task.ValueEquals(other.Task)
            && Title.ValueEquals(other.Title)
            && Model.ValueEquals(other.Model)
            && ModelParams.ValueEquals(other.ModelParams)
            && ContextLimit.ValueEquals(other.ContextLimit)
            && Status.ValueEquals(other.Status)
            && Result.ValueEquals(other.Result)
            && Output.ValueEquals(other.Output)
            && OutputSchema.ValueEquals(other.OutputSchema)
            && Error.ValueEquals(other.Error)
            && SessionId.ValueEquals(other.SessionId)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && AttachedFileIds.ValueEquals(other.AttachedFileIds)
            && Judgement.ValueEquals(other.Judgement)
            && TotalInputTokens.ValueEquals(other.TotalInputTokens)
            && TotalOutputTokens.ValueEquals(other.TotalOutputTokens)
            && TotalCostUsd.ValueEquals(other.TotalCostUsd)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Task);
        hash.AddValue(Title);
        hash.AddValue(Model);
        hash.AddValue(ModelParams);
        hash.AddValue(ContextLimit);
        hash.AddValue(Status);
        hash.AddValue(Result);
        hash.AddValue(Output);
        hash.AddValue(OutputSchema);
        hash.AddValue(Error);
        hash.AddValue(SessionId);
        hash.AddValue(WorkspaceId);
        hash.AddValue(AttachedFileIds);
        hash.AddValue(Judgement);
        hash.AddValue(TotalInputTokens);
        hash.AddValue(TotalOutputTokens);
        hash.AddValue(TotalCostUsd);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
