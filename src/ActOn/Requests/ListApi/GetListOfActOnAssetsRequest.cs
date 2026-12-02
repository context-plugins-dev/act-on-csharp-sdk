namespace ActOn.Requests.ListApi;

/// <summary>
/// The inputs of the GetListOfActOnAssets operation.
/// </summary>
public sealed record GetListOfActOnAssetsRequest
{
    /// <summary>
    /// Specify the type of assets to pull using one of the following values: "contact_list", "header", "footer", "sender", "media", "pages", "custom_events", "template_message", "draft_message", "landing_page", "sent_message", "triggered_message", "test_message", "failed_message", "scheduled_message"
    /// </summary>
    public string? Listingtype { get; init; }

    /// <summary>
    /// Specify the number of elements to fetch. (Maximum=1000)
    /// </summary>
    public int? Count { get; init; }

    /// <summary>
    /// Specify the element offset to begin the fetch
    /// </summary>
    public int Offset { get; init; } = 0;
}
