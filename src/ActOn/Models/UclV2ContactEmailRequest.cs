using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

public record UclV2ContactEmailRequest
{
    /// <summary>
    /// The contact's Act-On primary score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actonPrimaryScore")]
    public string? ActonPrimaryScore { get; init; }

    /// <summary>
    /// The contact's business city
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessCity")]
    public string? BusinessCity { get; init; }

    /// <summary>
    /// The contact's business country
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessCountry")]
    public string? BusinessCountry { get; init; }

    /// <summary>
    /// The contact's business fax number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessFax")]
    public string? BusinessFax { get; init; }

    /// <summary>
    /// The contact's business phone number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessPhone")]
    public string? BusinessPhone { get; init; }

    /// <summary>
    /// The contact's business state
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessState")]
    public string? BusinessState { get; init; }

    /// <summary>
    /// The contact's business street address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessStreet")]
    public string? BusinessStreet { get; init; }

    /// <summary>
    /// The contact's business website
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessWebsite")]
    public string? BusinessWebsite { get; init; }

    /// <summary>
    /// The contact's business zip code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessZip")]
    public string? BusinessZip { get; init; }

    /// <summary>
    /// The contact's company name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company")]
    public string? Company { get; init; }

    /// <summary>
    /// The contact's created date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdDate")]
    public string? CreatedDate { get; init; }

    /// <summary>
    /// Custom field data by column index
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyDictionary<string, JsonElement>? CustomFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The contact's Act-On date of birth in format YYY-MM-DD
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateOfBirth")]
    public string? DateOfBirth { get; init; }

    /// <summary>
    /// The contact's department
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("department")]
    public string? Department { get; init; }

    /// <summary>
    /// The contact's email address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>
    /// The external system id of the contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The contact's first name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The contact's home phone number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("homePhone")]
    public string? HomePhone { get; init; }

    /// <summary>
    /// The Act-On contacts id of the contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The contact's last name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The legacy record id of the contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("legacyRecordId")]
    public string? LegacyRecordId { get; init; }

    /// <summary>
    /// The contact's middle name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("middleName")]
    public string? MiddleName { get; init; }

    /// <summary>
    /// The contact's mobile phone number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mobilePhone")]
    public string? MobilePhone { get; init; }

    /// <summary>
    /// The object type of the contact in an external system
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectType")]
    public string? ObjectType { get; init; }

    /// <summary>
    /// The contact's personal city
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalCity")]
    public string? PersonalCity { get; init; }

    /// <summary>
    /// The contact's personal country
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalCountry")]
    public string? PersonalCountry { get; init; }

    /// <summary>
    /// The contact's personal state
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalState")]
    public string? PersonalState { get; init; }

    /// <summary>
    /// The contact's personal street address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalStreet")]
    public string? PersonalStreet { get; init; }

    /// <summary>
    /// The contact's personal website
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalWebsite")]
    public string? PersonalWebsite { get; init; }

    /// <summary>
    /// The contact's personal zip code
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalZip")]
    public string? PersonalZip { get; init; }

    /// <summary>
    /// A URL to the contact's picture
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("picture")]
    public string? Picture { get; init; }

    /// <summary>
    /// The contact's timezone
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// The contact's job title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// The contact's updated date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedDate")]
    public string? UpdatedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UclV2ContactEmailRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActonPrimaryScore.ValueEquals(other.ActonPrimaryScore)
            && BusinessCity.ValueEquals(other.BusinessCity)
            && BusinessCountry.ValueEquals(other.BusinessCountry)
            && BusinessFax.ValueEquals(other.BusinessFax)
            && BusinessPhone.ValueEquals(other.BusinessPhone)
            && BusinessState.ValueEquals(other.BusinessState)
            && BusinessStreet.ValueEquals(other.BusinessStreet)
            && BusinessWebsite.ValueEquals(other.BusinessWebsite)
            && BusinessZip.ValueEquals(other.BusinessZip)
            && Company.ValueEquals(other.Company)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && CustomFields.ValueEquals(other.CustomFields)
            && DateOfBirth.ValueEquals(other.DateOfBirth)
            && Department.ValueEquals(other.Department)
            && Email.ValueEquals(other.Email)
            && ExternalId.ValueEquals(other.ExternalId)
            && FirstName.ValueEquals(other.FirstName)
            && HomePhone.ValueEquals(other.HomePhone)
            && Id.ValueEquals(other.Id)
            && LastName.ValueEquals(other.LastName)
            && LegacyRecordId.ValueEquals(other.LegacyRecordId)
            && MiddleName.ValueEquals(other.MiddleName)
            && MobilePhone.ValueEquals(other.MobilePhone)
            && ObjectType.ValueEquals(other.ObjectType)
            && PersonalCity.ValueEquals(other.PersonalCity)
            && PersonalCountry.ValueEquals(other.PersonalCountry)
            && PersonalState.ValueEquals(other.PersonalState)
            && PersonalStreet.ValueEquals(other.PersonalStreet)
            && PersonalWebsite.ValueEquals(other.PersonalWebsite)
            && PersonalZip.ValueEquals(other.PersonalZip)
            && Picture.ValueEquals(other.Picture)
            && Timezone.ValueEquals(other.Timezone)
            && Title.ValueEquals(other.Title)
            && UpdatedDate.ValueEquals(other.UpdatedDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActonPrimaryScore);
        hash.AddValue(BusinessCity);
        hash.AddValue(BusinessCountry);
        hash.AddValue(BusinessFax);
        hash.AddValue(BusinessPhone);
        hash.AddValue(BusinessState);
        hash.AddValue(BusinessStreet);
        hash.AddValue(BusinessWebsite);
        hash.AddValue(BusinessZip);
        hash.AddValue(Company);
        hash.AddValue(CreatedDate);
        hash.AddValue(CustomFields);
        hash.AddValue(DateOfBirth);
        hash.AddValue(Department);
        hash.AddValue(Email);
        hash.AddValue(ExternalId);
        hash.AddValue(FirstName);
        hash.AddValue(HomePhone);
        hash.AddValue(Id);
        hash.AddValue(LastName);
        hash.AddValue(LegacyRecordId);
        hash.AddValue(MiddleName);
        hash.AddValue(MobilePhone);
        hash.AddValue(ObjectType);
        hash.AddValue(PersonalCity);
        hash.AddValue(PersonalCountry);
        hash.AddValue(PersonalState);
        hash.AddValue(PersonalStreet);
        hash.AddValue(PersonalWebsite);
        hash.AddValue(PersonalZip);
        hash.AddValue(Picture);
        hash.AddValue(Timezone);
        hash.AddValue(Title);
        hash.AddValue(UpdatedDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
