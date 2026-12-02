namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the GetRejectedRecordsFromAnUpload operation.
/// </summary>
public sealed record GetRejectedRecordsFromAnUploadRequest
{
    /// <summary>
    /// Use the name of the file in the response of the endpoint "Get List Upload Status" if there were records to failed.
    /// </summary>
    public string? Filename { get; init; }
}
