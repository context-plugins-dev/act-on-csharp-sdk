using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Api1MessageReportResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sent")]
    public int? Sent { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delivered")]
    public int? Delivered { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bounced")]
    public int? Bounced { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hardBounced")]
    public int? HardBounced { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("softBounced")]
    public int? SoftBounced { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opened")]
    public IReadOnlyList<int>? Opened { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveopened")]
    public IReadOnlyList<int>? Effectiveopened { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clicked")]
    public IReadOnlyList<int>? Clicked { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notsent")]
    public IReadOnlyList<int>? Notsent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notopened")]
    public int? Notopened { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("optout")]
    public int? Optout { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spam")]
    public int? Spam { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastOpen")]
    public string? LastOpen { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastClick")]
    public string? LastClick { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastOpenTS")]
    public long? LastOpenTs { get; init; } = 0L;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastClickTS")]
    public long? LastClickTs { get; init; } = 0L;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rebroadcast")]
    public int? Rebroadcast { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rebroadcastClick")]
    public int? RebroadcastClick { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("msgId")]
    public string? MsgId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentto")]
    public IReadOnlyList<string>? Sentto { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressedon")]
    public IReadOnlyList<JsonElement>? Suppressedon { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Api1MessageReportResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Sent.ValueEquals(other.Sent)
            && Delivered.ValueEquals(other.Delivered)
            && Bounced.ValueEquals(other.Bounced)
            && HardBounced.ValueEquals(other.HardBounced)
            && SoftBounced.ValueEquals(other.SoftBounced)
            && Opened.ValueEquals(other.Opened)
            && Effectiveopened.ValueEquals(other.Effectiveopened)
            && Clicked.ValueEquals(other.Clicked)
            && Notsent.ValueEquals(other.Notsent)
            && Notopened.ValueEquals(other.Notopened)
            && Optout.ValueEquals(other.Optout)
            && Spam.ValueEquals(other.Spam)
            && LastOpen.ValueEquals(other.LastOpen)
            && LastClick.ValueEquals(other.LastClick)
            && LastOpenTs.ValueEquals(other.LastOpenTs)
            && LastClickTs.ValueEquals(other.LastClickTs)
            && Rebroadcast.ValueEquals(other.Rebroadcast)
            && RebroadcastClick.ValueEquals(other.RebroadcastClick)
            && MsgId.ValueEquals(other.MsgId)
            && Subject.ValueEquals(other.Subject)
            && Title.ValueEquals(other.Title)
            && Sentto.ValueEquals(other.Sentto)
            && Suppressedon.ValueEquals(other.Suppressedon)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Sent);
        hash.AddValue(Delivered);
        hash.AddValue(Bounced);
        hash.AddValue(HardBounced);
        hash.AddValue(SoftBounced);
        hash.AddValue(Opened);
        hash.AddValue(Effectiveopened);
        hash.AddValue(Clicked);
        hash.AddValue(Notsent);
        hash.AddValue(Notopened);
        hash.AddValue(Optout);
        hash.AddValue(Spam);
        hash.AddValue(LastOpen);
        hash.AddValue(LastClick);
        hash.AddValue(LastOpenTs);
        hash.AddValue(LastClickTs);
        hash.AddValue(Rebroadcast);
        hash.AddValue(RebroadcastClick);
        hash.AddValue(MsgId);
        hash.AddValue(Subject);
        hash.AddValue(Title);
        hash.AddValue(Sentto);
        hash.AddValue(Suppressedon);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
