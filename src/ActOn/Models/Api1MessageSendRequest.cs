using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Api1MessageSendRequest
{
    /// <summary>
    /// Specify Message Title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Is this a custom message? ("Y","N")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iscustom")]
    public string? Iscustom { get; init; }

    /// <summary>
    /// Specify the verified sender email address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("senderemail")]
    public string? Senderemail { get; init; }

    /// <summary>
    /// Specify the verified sender name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sendername")]
    public string? Sendername { get; init; }

    /// <summary>
    /// Are you sending a text-only message? ("Y","N")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("istextonly")]
    public string? Istextonly { get; init; }

    /// <summary>
    /// Are you sending a transactional message? ("Y","N")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("istransactional")]
    public string? Istransactional { get; init; }

    /// <summary>
    /// Do you want to suppress duplicates? ("Y","N")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("issuppressduplicates")]
    public string? Issuppressduplicates { get; init; }

    /// <summary>
    /// Specify the list IDs if you are sending complete lists. (Comma-Separated)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sendtoids")]
    public string? Sendtoids { get; init; }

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

    /// <summary>
    /// If custom, specify a subject for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    /// <summary>
    /// If custom, specify the HTML for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("htmlbody")]
    public string? Htmlbody { get; init; }

    /// <summary>
    /// If custom, specify the TEXT body for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textbody")]
    public string? Textbody { get; init; }

    /// <summary>
    /// If custom, specify the header ID for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headerid")]
    public string? Headerid { get; init; }

    /// <summary>
    /// If custom, specify the footer ID for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("footerid")]
    public string? Footerid { get; init; }

    /// <summary>
    /// Specify the category ID of the subscription category to use for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("categoryid")]
    public string? Categoryid { get; init; }

    /// <summary>
    /// If custom, specify the logo ID for the message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logoid")]
    public string? Logoid { get; init; }

    /// <summary>
    /// If sending over time specify the time when you want the message end. ("UNIX epoch timestamp")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whenend")]
    public string? Whenend { get; init; }

    /// <summary>
    /// If sending in the recipients time set the fallback timezone if no timezone is present.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// If sending to a CRM list do you want to send a CRM note? ("true","false")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createcrmmsgsentnotes")]
    public string? Createcrmmsgsentnotes { get; init; }

    /// <summary>
    /// Specify the verified reply-to email address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replytoemail")]
    public string? Replytoemail { get; init; }

    /// <summary>
    /// Specify the verified reply-to name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replytoname")]
    public string? Replytoname { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
