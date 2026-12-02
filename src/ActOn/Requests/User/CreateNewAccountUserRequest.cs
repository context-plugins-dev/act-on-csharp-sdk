namespace ActOn.Requests.User;

/// <summary>
/// The inputs of the CreateNewAccountUser operation.
/// </summary>
public sealed record CreateNewAccountUserRequest
{
    /// <summary>
    /// "[{\n\"userType\":\"Marketing\",\n\"email\":\"name3@act-on.net\",\n\"firstName\":\"fName1\",\n\"lastName\":\"Surname1\",\n\"password\":\"pwxxx123\",\n\"title\":\"Marketing Manager\",\n\"phoneNumber\":\"111-111-1111\",\n\"mobileNumber\":\"111-111-1111\",\n\"faxNumber\":\"111-111-1111\",\n\"timeZone\":\"PT\",\n\"sendEmailConfirmation\":\"Y\"\n}\n]"
    /// </summary>
    public string? RawBody { get; init; }
}
