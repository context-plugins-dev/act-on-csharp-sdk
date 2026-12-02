namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the DownloadList operation.
/// </summary>
public sealed record DownloadListRequest
{
    /// <summary>
    /// Specify the list id
    /// </summary>
    public required string Listid { get; init; }

    /// <summary>
    /// Specify the number of elements to fetch. (Maximum=1000)
    /// </summary>
    public int? Count { get; init; }

    /// <summary>
    /// Specify the element offset to begin the fetch.
    /// </summary>
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Filter records modified before the specified date. Unix timestamps
    /// </summary>
    public string? Modbefore { get; init; }

    /// <summary>
    /// Filter records modified after the specified date. Unix timestamps
    /// </summary>
    public string? Modafter { get; init; }

    /// <summary>
    /// Filter records created before the specified date. Unix timestamps
    /// </summary>
    public string? Createdbefore { get; init; }

    /// <summary>
    /// Filter records created after the specified date. Unix timestamps
    /// </summary>
    public string? Createdafter { get; init; }

    /// <summary>
    /// Using a semicolon as the delimiter specify the fields (URLEncoded Required) you would like returned. &lt;p&gt;The query parameter "datequalifiers" cannot be used in conjunction with this option.&lt;/p&gt;
    /// </summary>
    public string? Fields { get; init; }

    /// <summary>
    /// A "true" values return the dates created and modified. These columns will be headed with the names "created_date" and "modified_date". &lt;p&gt;The query parameter "fields" cannot be used in conjunction with this option.&lt;/p&gt;
    /// </summary>
    public string? Datequalifiers { get; init; }

    /// <summary>
    /// Specify the desired response format. &lt;p&gt;("JSON", "CSV")&lt;/p&gt;
    /// </summary>
    public string? Responseformat { get; init; }
}
