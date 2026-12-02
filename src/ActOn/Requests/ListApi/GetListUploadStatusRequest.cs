namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the GetListUploadStatus operation.
/// </summary>
public sealed record GetListUploadStatusRequest
{
    /// <summary>
    /// Specify the "jobId" of the list being uploaded.
    /// </summary>
    public required string Jobid { get; init; }
}
