using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the CreateASegment operation.
/// </summary>
public sealed record CreateASegmentRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required int AccountId { get; init; }

    public UclV2SegmentRequest? Body { get; init; }
}
