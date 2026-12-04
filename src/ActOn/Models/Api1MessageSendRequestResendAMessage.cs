using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Api1MessageSendRequestResendAMessage
{
    /// <summary>
    /// Specify the list IDs if you are sending complete lists. (Comma-Separated)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sendtoids")]
    public string? Sendtoids { get; init; }

    /// <summary>
    /// Do you want to suppress duplicates? ("Y","N")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuppressduplicates")]
    public string? Issuppressduplicates { get; init; }

    /// <summary>
    /// Specify the list IDs of lists you would like to suppress against this send. (Comma-Separated)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressids")]
    public string? Suppressids { get; init; }

    /// <summary>
    /// Specify the record IDs if you are sending to specific records. (Comma-Separated)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sendtorecids")]
    public string? Sendtorecids { get; init; }

    /// <summary>
    /// Specify when the message should be sent. ("UNIX epoch timestamp")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("when")]
    public string? When { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
