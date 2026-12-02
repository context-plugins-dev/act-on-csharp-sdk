namespace ActOn.Requests.Program;

/// <summary>
/// The inputs of the GetListOfPrograms operation.
/// </summary>
public sealed record GetListOfProgramsRequest
{
    /// <summary>
    /// Specify the type of program you would like returned. ("TRACK" for automated programs, "EVENT" for webinars, "LIST_MAINT" for list maintenance)
    /// </summary>
    public string? Type { get; init; }
}
