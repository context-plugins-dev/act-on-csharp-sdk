using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ActOn.Core.Extensions;
using ActOn.Core.Models;

namespace ActOn.Models;

/// <summary>
/// The data query specification
/// </summary>
public record DataQueryRequestDto
{
    /// <summary>
    /// Locator of the other data source to join with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otherObject")]
    public string? OtherObject { get; init; }

    /// <summary>
    /// Optional locator (id, name) of the other data source dataset (if Custom Object) to join with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("otherDataset")]
    public string? OtherDataset { get; init; }

    /// <summary>
    /// List of fields to select. Must be prefixed with 'aoc.' for Act-On Contacts fields or 'co.' for custom object fields. Use 'aoc.*' or 'co.*' to select all fields from respective source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectFields")]
    [MinLength(0)]
    [MaxLength(2000)]
    public IReadOnlyList<string>? SelectFields { get; init; }

    /// <summary>
    /// Page number (0-based). DEPRECATED: Use pagination object instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page")]
    public int? Page { get; init; }

    /// <summary>
    /// Number of items per page. DEPRECATED: Use pagination object instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("size")]
    public int? Size { get; init; }

    /// <summary>
    /// Pagination information supporting both offset and cursor-based pagination
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagination")]
    public PaginationDtoDataQueryRequestDto? Pagination { get; init; }

    /// <summary>
    /// Sort by field. Reference Act-On Contacts fields by the prefix <c>aoc.</c> if they overlap with custom object fields. DEPRECATED: Use sortFields instead for multiple field sorting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortBy")]
    public string? SortBy { get; init; }

    /// <summary>
    /// Sort direction. Either <c>asc</c> or <c>desc</c>. If anything else no sorting will be applied. DEPRECATED: Use sortFields instead for multiple field sorting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortByDirection")]
    public string? SortByDirection { get; init; }

    /// <summary>
    /// List of fields to sort by with their directions. Takes precedence over sortBy/sortByDirection. Each field must be prefixed with 'aoc.' for Act-On Contacts fields or 'co.' for custom object fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortFields")]
    [MinLength(0)]
    [MaxLength(10)]
    public IReadOnlyList<SortFieldDto>? SortFields { get; init; }

    /// <summary>
    /// Filter expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filterExpression")]
    public string? FilterExpression { get; init; }

    /// <summary>
    /// Join strategy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("joinStrategy")]
    public JoinStrategyDtoDataQueryRequestDto? JoinStrategy { get; init; }

    /// <summary>
    /// Search term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("searchTerm")]
    public string? SearchTerm { get; init; }

    /// <summary>
    /// Override timezone for all DATETIME fields in the query. Must be a valid timezone identifier (e.g., 'US/Eastern', 'Europe/London', 'UTC'). If specified, this overrides both account-level and field-level timezone settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datetimeFieldsTimezone")]
    public string? DatetimeFieldsTimezone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataQueryRequestDto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OtherObject.ValueEquals(other.OtherObject)
            && OtherDataset.ValueEquals(other.OtherDataset)
            && SelectFields.ValueEquals(other.SelectFields)
            && Page.ValueEquals(other.Page)
            && Size.ValueEquals(other.Size)
            && Pagination.ValueEquals(other.Pagination)
            && SortBy.ValueEquals(other.SortBy)
            && SortByDirection.ValueEquals(other.SortByDirection)
            && SortFields.ValueEquals(other.SortFields)
            && FilterExpression.ValueEquals(other.FilterExpression)
            && JoinStrategy.ValueEquals(other.JoinStrategy)
            && SearchTerm.ValueEquals(other.SearchTerm)
            && DatetimeFieldsTimezone.ValueEquals(other.DatetimeFieldsTimezone)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OtherObject);
        hash.AddValue(OtherDataset);
        hash.AddValue(SelectFields);
        hash.AddValue(Page);
        hash.AddValue(Size);
        hash.AddValue(Pagination);
        hash.AddValue(SortBy);
        hash.AddValue(SortByDirection);
        hash.AddValue(SortFields);
        hash.AddValue(FilterExpression);
        hash.AddValue(JoinStrategy);
        hash.AddValue(SearchTerm);
        hash.AddValue(DatetimeFieldsTimezone);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
