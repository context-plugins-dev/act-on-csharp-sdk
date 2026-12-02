namespace ActOn.Requests.Campaigns;

/// <summary>
/// The inputs of the GetCampaign operation.
/// </summary>
public sealed record GetCampaignRequest
{
    /// <summary>
    /// Specify the ID of the Campaign
    /// </summary>
    public required string Id { get; init; }
}
