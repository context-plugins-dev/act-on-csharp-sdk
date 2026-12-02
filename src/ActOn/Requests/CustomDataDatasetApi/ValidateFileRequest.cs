using ActOn.Core.Models;

namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the ValidateFile operation.
/// </summary>
public sealed record ValidateFileRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The schema Id for this request
    /// </summary>
    public required string ObjectId { get; init; }

    /// <summary>
    /// The file to validate.
    /// </summary>
    public required BinaryContent File { get; init; }

    /// <summary>
    /// The type of file being ingested. Either csv or json. Default is csv.
    /// </summary>
    public string? FileType { get; init; }
}
