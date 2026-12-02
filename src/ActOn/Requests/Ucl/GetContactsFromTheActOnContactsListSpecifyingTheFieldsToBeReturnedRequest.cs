using ActOn.Models;

namespace ActOn.Requests.Ucl;

/// <summary>
/// The inputs of the GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturned operation.
/// </summary>
public sealed record GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedRequest
{
    /// <summary>
    /// The Act-On account Id for this request
    /// </summary>
    public required string AccountId { get; init; }

    /// <summary>
    /// Optional filter for retrieving records created after the specified timestamp in seconds &lt;p&gt;Use example value: Unix Timestamp in seconds&lt;/p&gt;
    /// </summary>
    public string? CreatedAfter { get; init; }

    /// <summary>
    /// Optional filter for retrieving records created before the specified timestamp in seconds
    /// </summary>
    public string? CreatedBefore { get; init; }

    /// <summary>
    /// The page number to retrieve
    /// </summary>
    public int Page { get; init; } = 0;

    /// <summary>
    /// The number of records to retrieve per page
    /// </summary>
    public int PageSize { get; init; } = 50;

    /// <summary>
    /// Optional filter for retrieving records updated after the specified timestamp in seconds  &lt;p&gt;Use example value: Unix Timestamp in seconds&lt;/p&gt;
    /// </summary>
    public string? UpdatedAfter { get; init; }

    /// <summary>
    /// Optional filter for retrieving records updated before the specified timestamp in seconds  &lt;p&gt;Use example value: Unix Timestamp in seconds&lt;/p&gt;
    /// </summary>
    public string? UpdatedBefore { get; init; }

    public UclV2ContactByFieldsRequest? Body { get; init; }
}
