using System;
using System.Text.Json.Serialization;
using ActOn.Core.Enum;

namespace ActOn.Models.Enums;

/// <summary>
/// Include to select one of the standard contact fields
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StandardFieldMapping>))]
public sealed record StandardFieldMapping : OpenStringEnum<StandardFieldMapping>
{
    private StandardFieldMapping(string value) : base(value)
    {
    }

    public static readonly StandardFieldMapping Email = new("EMAIL");

    public static readonly StandardFieldMapping FirstName = new("FIRST_NAME");

    public static readonly StandardFieldMapping MiddleName = new("MIDDLE_NAME");

    public static readonly StandardFieldMapping LastName = new("LAST_NAME");

    public static readonly StandardFieldMapping Company = new("COMPANY");

    public static readonly StandardFieldMapping Title = new("TITLE");

    public static readonly StandardFieldMapping Department = new("DEPARTMENT");

    public static readonly StandardFieldMapping BusinessStreet = new("BUSINESS_STREET");

    public static readonly StandardFieldMapping BusinessCity = new("BUSINESS_CITY");

    public static readonly StandardFieldMapping BusinessState = new("BUSINESS_STATE");

    public static readonly StandardFieldMapping BusinessZip = new("BUSINESS_ZIP");

    public static readonly StandardFieldMapping BusinessCountry = new("BUSINESS_COUNTRY");

    public static readonly StandardFieldMapping PersonalStreet = new("PERSONAL_STREET");

    public static readonly StandardFieldMapping PersonalCity = new("PERSONAL_CITY");

    public static readonly StandardFieldMapping PersonalState = new("PERSONAL_STATE");

    public static readonly StandardFieldMapping PersonalZip = new("PERSONAL_ZIP");

    public static readonly StandardFieldMapping PersonalCountry = new("PERSONAL_COUNTRY");

    public static readonly StandardFieldMapping BusinessPhone = new("BUSINESS_PHONE");

    public static readonly StandardFieldMapping BusinessFax = new("BUSINESS_FAX");

    public static readonly StandardFieldMapping HomePhone = new("HOME_PHONE");

    public static readonly StandardFieldMapping MobilePhone = new("MOBILE_PHONE");

    public static readonly StandardFieldMapping BusinessWebsite = new("BUSINESS_WEBSITE");

    public static readonly StandardFieldMapping PersonalWebsite = new("PERSONAL_WEBSITE");

    public static readonly StandardFieldMapping Picture = new("PICTURE");

    public static readonly StandardFieldMapping Timezone = new("TIMEZONE");

    public static readonly StandardFieldMapping DateOfBirth = new("DATE_OF_BIRTH");

    public TResult Match<TResult>(Func<TResult> onEmail,
        Func<TResult> onFirstName,
        Func<TResult> onMiddleName,
        Func<TResult> onLastName,
        Func<TResult> onCompany,
        Func<TResult> onTitle,
        Func<TResult> onDepartment,
        Func<TResult> onBusinessStreet,
        Func<TResult> onBusinessCity,
        Func<TResult> onBusinessState,
        Func<TResult> onBusinessZip,
        Func<TResult> onBusinessCountry,
        Func<TResult> onPersonalStreet,
        Func<TResult> onPersonalCity,
        Func<TResult> onPersonalState,
        Func<TResult> onPersonalZip,
        Func<TResult> onPersonalCountry,
        Func<TResult> onBusinessPhone,
        Func<TResult> onBusinessFax,
        Func<TResult> onHomePhone,
        Func<TResult> onMobilePhone,
        Func<TResult> onBusinessWebsite,
        Func<TResult> onPersonalWebsite,
        Func<TResult> onPicture,
        Func<TResult> onTimezone,
        Func<TResult> onDateOfBirth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Email => onEmail(),
            _ when this == FirstName => onFirstName(),
            _ when this == MiddleName => onMiddleName(),
            _ when this == LastName => onLastName(),
            _ when this == Company => onCompany(),
            _ when this == Title => onTitle(),
            _ when this == Department => onDepartment(),
            _ when this == BusinessStreet => onBusinessStreet(),
            _ when this == BusinessCity => onBusinessCity(),
            _ when this == BusinessState => onBusinessState(),
            _ when this == BusinessZip => onBusinessZip(),
            _ when this == BusinessCountry => onBusinessCountry(),
            _ when this == PersonalStreet => onPersonalStreet(),
            _ when this == PersonalCity => onPersonalCity(),
            _ when this == PersonalState => onPersonalState(),
            _ when this == PersonalZip => onPersonalZip(),
            _ when this == PersonalCountry => onPersonalCountry(),
            _ when this == BusinessPhone => onBusinessPhone(),
            _ when this == BusinessFax => onBusinessFax(),
            _ when this == HomePhone => onHomePhone(),
            _ when this == MobilePhone => onMobilePhone(),
            _ when this == BusinessWebsite => onBusinessWebsite(),
            _ when this == PersonalWebsite => onPersonalWebsite(),
            _ when this == Picture => onPicture(),
            _ when this == Timezone => onTimezone(),
            _ when this == DateOfBirth => onDateOfBirth(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmail,
        Action onFirstName,
        Action onMiddleName,
        Action onLastName,
        Action onCompany,
        Action onTitle,
        Action onDepartment,
        Action onBusinessStreet,
        Action onBusinessCity,
        Action onBusinessState,
        Action onBusinessZip,
        Action onBusinessCountry,
        Action onPersonalStreet,
        Action onPersonalCity,
        Action onPersonalState,
        Action onPersonalZip,
        Action onPersonalCountry,
        Action onBusinessPhone,
        Action onBusinessFax,
        Action onHomePhone,
        Action onMobilePhone,
        Action onBusinessWebsite,
        Action onPersonalWebsite,
        Action onPicture,
        Action onTimezone,
        Action onDateOfBirth,
        Action<string> otherwise)
    {
        if (this == Email) onEmail();
        else if (this == FirstName) onFirstName();
        else if (this == MiddleName) onMiddleName();
        else if (this == LastName) onLastName();
        else if (this == Company) onCompany();
        else if (this == Title) onTitle();
        else if (this == Department) onDepartment();
        else if (this == BusinessStreet) onBusinessStreet();
        else if (this == BusinessCity) onBusinessCity();
        else if (this == BusinessState) onBusinessState();
        else if (this == BusinessZip) onBusinessZip();
        else if (this == BusinessCountry) onBusinessCountry();
        else if (this == PersonalStreet) onPersonalStreet();
        else if (this == PersonalCity) onPersonalCity();
        else if (this == PersonalState) onPersonalState();
        else if (this == PersonalZip) onPersonalZip();
        else if (this == PersonalCountry) onPersonalCountry();
        else if (this == BusinessPhone) onBusinessPhone();
        else if (this == BusinessFax) onBusinessFax();
        else if (this == HomePhone) onHomePhone();
        else if (this == MobilePhone) onMobilePhone();
        else if (this == BusinessWebsite) onBusinessWebsite();
        else if (this == PersonalWebsite) onPersonalWebsite();
        else if (this == Picture) onPicture();
        else if (this == Timezone) onTimezone();
        else if (this == DateOfBirth) onDateOfBirth();
        else otherwise(Value);
    }
}
