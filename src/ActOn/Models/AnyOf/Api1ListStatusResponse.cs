using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models.AnyOf;

[JsonConverter(typeof(Api1ListStatusResponseConverter))]
public record Api1ListStatusResponse
{
    private readonly Optional<SuccessfulResponse> _successfulResponseValue;

    private readonly Optional<JobRunning> _jobRunningValue;

    private readonly Optional<JobPending> _jobPendingValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Api1ListStatusResponse(Optional<SuccessfulResponse> successfulResponseValue,
        Optional<JobRunning> jobRunningValue,
        Optional<JobPending> jobPendingValue,
        Optional<UnknownArm> unknownValue)
    {
        _successfulResponseValue = successfulResponseValue;
        _jobRunningValue = jobRunningValue;
        _jobPendingValue = jobPendingValue;
        _unknownValue = unknownValue;
    }

    public static Api1ListStatusResponse SuccessfulResponse(SuccessfulResponse value) =>
        new(Optional<SuccessfulResponse>.Some(value), default, default, default);

    public static Api1ListStatusResponse JobRunning(JobRunning value) =>
        new(default, Optional<JobRunning>.Some(value), default, default);

    public static Api1ListStatusResponse JobPending(JobPending value) =>
        new(default, default, Optional<JobPending>.Some(value), default);

    internal static Api1ListStatusResponse Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetSuccessfulResponse([NotNullWhen(true)] out SuccessfulResponse? value) =>
        _successfulResponseValue.TryGetValue(out value);

    public bool TryGetJobRunning([NotNullWhen(true)] out JobRunning? value) => _jobRunningValue.TryGetValue(out value);

    public bool TryGetJobPending([NotNullWhen(true)] out JobPending? value) => _jobPendingValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Api1ListStatusResponse(SuccessfulResponse value) => SuccessfulResponse(value);

    public static implicit operator Api1ListStatusResponse(JobRunning value) => JobRunning(value);

    public static implicit operator Api1ListStatusResponse(JobPending value) => JobPending(value);

    public TResult Match<TResult>(Func<SuccessfulResponse, TResult> onSuccessfulResponse,
        Func<JobRunning, TResult> onJobRunning,
        Func<JobPending, TResult> onJobPending,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSuccessfulResponse(out var successfulResponseValue) => onSuccessfulResponse(
                successfulResponseValue),
            _ when TryGetJobRunning(out var jobRunningValue) => onJobRunning(jobRunningValue),
            _ when TryGetJobPending(out var jobPendingValue) => onJobPending(jobPendingValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Api1ListStatusResponse)} holds no value.")
        };

    public void Match(Action<SuccessfulResponse> onSuccessfulResponse,
        Action<JobRunning> onJobRunning,
        Action<JobPending> onJobPending,
        Action<JsonElement> otherwise)
    {
        if (TryGetSuccessfulResponse(out var successfulResponseValue)) onSuccessfulResponse(successfulResponseValue);
        else if (TryGetJobRunning(out var jobRunningValue)) onJobRunning(jobRunningValue);
        else if (TryGetJobPending(out var jobPendingValue)) onJobPending(jobPendingValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Api1ListStatusResponse)} holds no value.");
    }

    public virtual bool Equals(Api1ListStatusResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetSuccessfulResponse(out var value) => other.TryGetSuccessfulResponse(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetJobRunning(out var value) => other.TryGetJobRunning(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetJobPending(out var value) => other.TryGetJobPending(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetSuccessfulResponse(out var successfulResponseValue))
        {
            hash.Add(0);
            hash.AddValue(successfulResponseValue);
        }
        else if (TryGetJobRunning(out var jobRunningValue))
        {
            hash.Add(1);
            hash.AddValue(jobRunningValue);
        }
        else if (TryGetJobPending(out var jobPendingValue))
        {
            hash.Add(2);
            hash.AddValue(jobPendingValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class Api1ListStatusResponseConverter : JsonConverter<Api1ListStatusResponse>
{
    public override Api1ListStatusResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<SuccessfulResponse>(root, options, out var successfulResponseValue))
        {
            return Api1ListStatusResponse.SuccessfulResponse(successfulResponseValue);
        }
        if (JsonSerializer.TryDeserialize<JobRunning>(root, options, out var jobRunningValue))
        {
            return Api1ListStatusResponse.JobRunning(jobRunningValue);
        }
        if (JsonSerializer.TryDeserialize<JobPending>(root, options, out var jobPendingValue))
        {
            return Api1ListStatusResponse.JobPending(jobPendingValue);
        }
        return Api1ListStatusResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Api1ListStatusResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetSuccessfulResponse(out var successfulResponseValue))
        {
            JsonSerializer.Serialize(writer, successfulResponseValue, options);
        }
        else if (value.TryGetJobRunning(out var jobRunningValue))
        {
            JsonSerializer.Serialize(writer, jobRunningValue, options);
        }
        else if (value.TryGetJobPending(out var jobPendingValue))
        {
            JsonSerializer.Serialize(writer, jobPendingValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Api1ListStatusResponse)} contains no valid value to serialize.");
        }
    }
}
