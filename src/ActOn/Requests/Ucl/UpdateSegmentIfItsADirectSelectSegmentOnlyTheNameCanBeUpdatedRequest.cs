using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated operation.
/// </summary>
public sealed record UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// The Act-On segment Id for this request
    /// </summary>
    public required string SegmentId { get; init; }

    public UclV2SegmentRequestUpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated? Body { get; init; }
}
