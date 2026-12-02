using System.Text.Json.Serialization;
using ActOn.Core.Models;

namespace ActOn.Models;

public record Api1CustomeventsRequest
{
    /// <summary>
    /// Specify a unique name for the custom event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destination")]
    public string? Destination { get; init; }

    /// <summary>
    /// Set field separator character ("TAB", "COMMA", "SEMICOLON", "SPACE" )
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldseparator")]
    public string? Fieldseparator { get; init; }

    /// <summary>
    /// Set field quote character ("NONE", "SINGLE_QUOTE", "DOUBLE_QUOTE")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quotecharacter")]
    public string? Quotecharacter { get; init; }

    /// <summary>
    /// Does the first row of the source data contain a heading? ("Y","N")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstrow")]
    public string? Firstrow { get; init; }

    /// <summary>
    /// Set the event type of the custom event. ("CUSTOM_DOWNLOADED", "CUSTOM_REGISTERED", "CUSTOM_ATTENDED", "CUSTOM_GENERAL", "CUSTOM_GENERAL1", "CUSTOM_GENERAL2", "CUSTOM_GENERAL3", "CUSTOM_GENERAL4", "CUSTOM_GENERAL5")
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customeventaction")]
    public string? Customeventaction { get; init; }

    /// <summary>
    /// Column index (zero-based) for email in the source file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emailcolidx")]
    public string? Emailcolidx { get; init; }

    /// <summary>
    /// Column index (zero-based) for the date for the custom event in the source file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datecolidx")]
    public string? Datecolidx { get; init; }

    /// <summary>
    /// Column index (zero-based) for the event title for the custom event in the source file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("titlecolidx")]
    public string? Titlecolidx { get; init; }

    /// <summary>
    /// dateformat Examples: &lt;p&gt;   SLASH FORMATS: MM/dd/yyyy (01/25/2023) dd/MM/yyyy (25/01/2023) MM/dd/yy (01/25/2023) dd/MM/yy (01/25/23) yyyy/MM/dd (2023/01/25) &lt;/p&gt; &lt;p&gt;DASH FORMATS: MM-dd-yyyy (01-25-2023) dd-MM-yyyy (25-01-2023) MM-dd-yy (01-25-2023) dd-MM-yy (01-25-23) yyyy-MM-dd (2023-01-25)   &lt;/p&gt;  &lt;p&gt; TEXTUAL MONTH: dd MMM yyyy (25 Jan 2032) MMM dd yyyy (Jan 25 2023) dd MMMM yyyy (25 Jaunuary 2023) EEE, dd MMM yyyy (Tue, 25 Jan 2023) EEEE, dd MMMM yyyy (Tuesday, 25 January 2023) &lt;/p&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateformat")]
    public string? Dateformat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filename")]
    public string? Filename { get; init; }

    /// <summary>
    /// Column index (zero-based) for an optional note from the source file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notecolidx")]
    public string? Notecolidx { get; init; }

    /// <summary>
    /// Set the number of new titles you expect to add from the source file. There's no need to count existing titles already within the custom touch event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("titlecount")]
    public string? Titlecount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("File")]
    public BinaryContent? File { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
