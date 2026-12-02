using ActOn.Core.Models;
using ActOn.Models.Enums;

namespace ActOn.Requests.CustomDataDatasetApi;

/// <summary>
/// The inputs of the IngestFile operation.
/// </summary>
public sealed record IngestFileRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Custom ObjectId for this request
    /// </summary>
    public required string ObjectId { get; init; }

    /// <summary>
    /// The dataset ID or name
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// The ingest mode (UPSERT, REPLACE, or DELETE)
    /// </summary>
    public IngestMode IngestMode { get; init; } = IngestMode.Upsert;

    /// <summary>
    /// Whether to create a new dataset
    /// </summary>
    public bool CreateNewDataset { get; init; } = false;

    /// <summary>
    /// Whether to abort on invalid row
    /// </summary>
    public bool AbortOnInvalidRow { get; init; } = false;

    /// <summary>
    /// Dataset description
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// File type (csv or json)
    /// </summary>
    public string FileType { get; init; } = "csv";

    public required BinaryContent File { get; init; }
}
