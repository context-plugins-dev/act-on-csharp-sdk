# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [ActOnClient](src/ActOn/ActOnClient.cs)

## Account

> Source: [Account](src/ActOn/Api/Account.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetDefinedEmailSenders(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of all defined email senders for the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Account.GetDefinedEmailSenders();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Campaigns

> Source: [Campaigns](src/ActOn/Api/Campaigns.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetCampaign(GetCampaignRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use to retrieve a listing of emails by type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.GetCampaign(new GetCampaignRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCampaignRequest](src/ActOn/Requests/Campaigns/GetCampaignRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetCampaignsList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use to retrieve a listing of emails by type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Campaigns.GetCampaignsList();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomDataDatasetApi

> Source: [CustomDataDatasetApi](src/ActOn/Api/CustomDataDatasetApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateDataset(CreateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an empty dataset for a specific Custom Data schema

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.CreateDataset(new CreateDatasetRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Body = new CreateDatasetRequestDto(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateDatasetError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDatasetRequest](src/ActOn/Requests/CustomDataDatasetApi/CreateDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[CreateDatasetError](src/ActOn/Errors/CreateDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteDataset(DeleteDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently removes a dataset and all its data

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.DeleteDataset(new DeleteDatasetRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteDatasetError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDatasetRequest](src/ActOn/Requests/CustomDataDatasetApi/DeleteDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteDatasetError](src/ActOn/Errors/DeleteDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteIds(DeleteIdsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.DeleteIds(new DeleteIdsRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Identifier = "some example string",
        Body = new DeleteRecordsRequestDto(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteIdsError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIdsRequest](src/ActOn/Requests/CustomDataDatasetApi/DeleteIdsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteIdsError](src/ActOn/Errors/DeleteIdsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DescribeDataset(DescribeDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a dataset

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.DescribeDataset(new DescribeDatasetRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Identifier = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DescribeDatasetError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDatasetRequest](src/ActOn/Requests/CustomDataDatasetApi/DescribeDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DescribeDatasetError](src/ActOn/Errors/DescribeDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetJobReport(GetJobReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a report for a completed job

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CustomDataDatasetApi.GetJobReport(new GetJobReportRequest
    {
        AccountId = "some example string",
        JobId = "some example string",
    });
}
catch (ApiException<GetJobReportError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobReportRequest](src/ActOn/Requests/CustomDataDatasetApi/GetJobReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetJobReportError](src/ActOn/Errors/GetJobReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetJobStatus(GetJobStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

If complete and not successful, also retrieves the report download endpoint

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.GetJobStatus(new GetJobStatusRequest
    {
        AccountId = "some example string",
        JobId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetJobStatusError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobStatusRequest](src/ActOn/Requests/CustomDataDatasetApi/GetJobStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetJobStatusError](src/ActOn/Errors/GetJobStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; IngestFile(IngestFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Uploads and processes a data file for the specified dataset

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.IngestFile(new IngestFileRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Identifier = "some example string",
        File = Array.Empty<byte>(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<IngestFileError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IngestFileRequest](src/ActOn/Requests/CustomDataDatasetApi/IngestFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[IngestFileError](src/ActOn/Errors/IngestFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; IngestJsonStream(IngestJsonStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Processes a JSON data stream for the specified dataset

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.IngestJsonStream(new IngestJsonStreamRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Identifier = "some example string",
        IngestMode = "some example string",
        AbortOnInvalidRow = true,
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<IngestJsonStreamError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IngestJsonStreamRequest](src/ActOn/Requests/CustomDataDatasetApi/IngestJsonStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[IngestJsonStreamError](src/ActOn/Errors/IngestJsonStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ListAllDatasets(ListAllDatasetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all datasets available for the account

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.ListAllDatasets(new ListAllDatasetsRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ListAllDatasetsError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllDatasetsRequest](src/ActOn/Requests/CustomDataDatasetApi/ListAllDatasetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[ListAllDatasetsError](src/ActOn/Errors/ListAllDatasetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ListDatasetsBySchemaId(ListDatasetsBySchemaIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns all datasets for a specific custom object schema

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.ListDatasetsBySchemaId(new ListDatasetsBySchemaIdRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ListDatasetsBySchemaIdError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDatasetsBySchemaIdRequest](src/ActOn/Requests/CustomDataDatasetApi/ListDatasetsBySchemaIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[ListDatasetsBySchemaIdError](src/ActOn/Errors/ListDatasetsBySchemaIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateDataset(UpdateDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies metadata for an existing dataset

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.UpdateDataset(new UpdateDatasetRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Identifier = "some example string",
        Body = new UpdateDatasetRequestDto(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateDatasetError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDatasetRequest](src/ActOn/Requests/CustomDataDatasetApi/UpdateDatasetRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateDatasetError](src/ActOn/Errors/UpdateDatasetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ValidateFile(ValidateFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks if a file is valid for the specified schema

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataDatasetApi.ValidateFile(new ValidateFileRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        File = Array.Empty<byte>(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ValidateFileError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ValidateFileRequest](src/ActOn/Requests/CustomDataDatasetApi/ValidateFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[ValidateFileError](src/ActOn/Errors/ValidateFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomDataQueryApi

> Source: [CustomDataQueryApi](src/ActOn/Api/CustomDataQueryApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CacheHydrationPreflight(CacheHydrationPreflightRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs cache hydration to optimize subsequent query performance

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataQueryApi.CacheHydrationPreflight(new CacheHydrationPreflightRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CacheHydrationPreflightError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CacheHydrationPreflightRequest](src/ActOn/Requests/CustomDataQueryApi/CacheHydrationPreflightRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[CacheHydrationPreflightError](src/ActOn/Errors/CacheHydrationPreflightError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; InternalQueryData(InternalQueryDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs an internal query on custom object data with a simple join with Account Object Context

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataQueryApi.InternalQueryData(new InternalQueryDataRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        DatasetId = "some example string",
        Body = new DataQueryRequestDto(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<InternalQueryDataError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[InternalQueryDataRequest](src/ActOn/Requests/CustomDataQueryApi/InternalQueryDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[InternalQueryDataError](src/ActOn/Errors/InternalQueryDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; QueryData(QueryDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Performs a query on Custom Data dataset with a simple join with Account Object Context

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataQueryApi.QueryData(new QueryDataRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        DatasetId = "some example string",
        Body = new DataQueryRequestDto(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<QueryDataError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[QueryDataRequest](src/ActOn/Requests/CustomDataQueryApi/QueryDataRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[QueryDataError](src/ActOn/Errors/QueryDataError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomDataSchemaApi

> Source: [CustomDataSchemaApi](src/ActOn/Api/CustomDataSchemaApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddFields(AddFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataSchemaApi.AddFields(new AddFieldsRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Body = [new FieldDefinitionDto()],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddFieldsError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddFieldsRequest](src/ActOn/Requests/CustomDataSchemaApi/AddFieldsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddFieldsError](src/ActOn/Errors/AddFieldsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateSchema(CreateSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataSchemaApi.CreateSchema(new CreateSchemaRequest
    {
        AccountId = "some example string",
        Body = new CreateSchemaRequestDto(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CreateSchemaError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSchemaRequest](src/ActOn/Requests/CustomDataSchemaApi/CreateSchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[CreateSchemaError](src/ActOn/Errors/CreateSchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAllSchemas(DeleteAllSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataSchemaApi.DeleteAllSchemas(new DeleteAllSchemasRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteAllSchemasError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAllSchemasRequest](src/ActOn/Requests/CustomDataSchemaApi/DeleteAllSchemasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteAllSchemasError](src/ActOn/Errors/DeleteAllSchemasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFields(DeleteFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataSchemaApi.DeleteFields(new DeleteFieldsRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Body = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFieldsError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFieldsRequest](src/ActOn/Requests/CustomDataSchemaApi/DeleteFieldsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteFieldsError](src/ActOn/Errors/DeleteFieldsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSchema(DeleteSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataSchemaApi.DeleteSchema(new DeleteSchemaRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSchemaError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSchemaRequest](src/ActOn/Requests/CustomDataSchemaApi/DeleteSchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteSchemaError](src/ActOn/Errors/DeleteSchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAllSchemas(GetAllSchemasRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get all Custom Data schemas

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataSchemaApi.GetAllSchemas(new GetAllSchemasRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetAllSchemasError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAllSchemasRequest](src/ActOn/Requests/CustomDataSchemaApi/GetAllSchemasRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetAllSchemasError](src/ActOn/Errors/GetAllSchemasError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetSchema(GetSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a Custom Data schema

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataSchemaApi.GetSchema(new GetSchemaRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetSchemaError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSchemaRequest](src/ActOn/Requests/CustomDataSchemaApi/GetSchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetSchemaError](src/ActOn/Errors/GetSchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateFields(UpdateFieldsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a Custom Data schema fields basic properties

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataSchemaApi.UpdateFields(new UpdateFieldsRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Body = [new FieldDefinitionDto()],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateFieldsError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFieldsRequest](src/ActOn/Requests/CustomDataSchemaApi/UpdateFieldsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateFieldsError](src/ActOn/Errors/UpdateFieldsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateSchema(UpdateSchemaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomDataSchemaApi.UpdateSchema(new UpdateSchemaRequest
    {
        AccountId = "some example string",
        ObjectId = "some example string",
        Body = new CreateSchemaRequestDto(),
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateSchemaError> ex)
{
    if (ex.Error.TryGetHttpErrorResponse(out var error))
    {
        // TODO: Handle 'error' of type HttpErrorResponse
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSchemaRequest](src/ActOn/Requests/CustomDataSchemaApi/UpdateSchemaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateSchemaError](src/ActOn/Errors/UpdateSchemaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomEvents

> Source: [CustomEvents](src/ActOn/Api/CustomEvents.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetUploadCustomEventStatus(GetUploadCustomEventStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the status of a custom event upload a simple HTTP GET to the Fact & Reporting API

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomEvents.GetUploadCustomEventStatus(new GetUploadCustomEventStatusRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetUploadCustomEventStatusRequest](src/ActOn/Requests/CustomEvents/GetUploadCustomEventStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UploadCustomEvents(UploadCustomEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Upload a set of custom events with a simple HTTP POST to the Fact API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomEvents.UploadCustomEvents(new UploadCustomEventsRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadCustomEventsRequest](src/ActOn/Requests/CustomEvents/UploadCustomEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ete

> Source: [Ete](src/ActOn/Api/Ete.cs)

<details>
<summary><code>Task&lt;EteV1EmailResponse&gt; EteRequest(EteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ete.EteRequest(new EteRequest
    {
        Accountid = "some example string",
        Templateid = "some example string",
    });
    // TODO: Handle 'response' of type EteV1EmailResponse
}
catch (ApiException<EteRequestError> ex)
{
    if (ex.Error.TryGetEteV1EmailResponseEteRequest(out var error))
    {
        // TODO: Handle 'error' of type EteV1EmailResponseEteRequest
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EteRequest](src/ActOn/Requests/Ete/EteRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EteV1EmailResponse](src/ActOn/Models/EteV1EmailResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[EteRequestError](src/ActOn/Errors/EteRequestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Footer

> Source: [Footer](src/ActOn/Api/Footer.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddANewFooter(AddANewFooterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a new footer to your account. To view default formatting for footers, use the Get footer list API. The default footer (id 0) contains standard elements that you might want to re-use while creating a new footer.
When you add a new footer, Act-On automatically assigns an id. You can, however, assign a meaningful footer title of your choosing.

NOTE: the request must be URL form encoded.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Footer.AddANewFooter(new AddANewFooterRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddANewFooterRequest](src/ActOn/Requests/Footer/AddANewFooterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAFooter(DeleteAFooterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing footer from the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Footer.DeleteAFooter(new DeleteAFooterRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAFooterRequest](src/ActOn/Requests/Footer/DeleteAFooterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAFooter(GetAFooterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the specified footer by ID. Act-On assigns integer IDs to footers in numerical order when added, starting with the default footer with ID of 0 at account initiation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Footer.GetAFooter(new GetAFooterRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAFooterRequest](src/ActOn/Requests/Footer/GetAFooterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetFooterList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of footers in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Footer.GetFooterList();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateAFooter(UpdateAFooterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing footer in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Footer.UpdateAFooter(new UpdateAFooterRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAFooterRequest](src/ActOn/Requests/Footer/UpdateAFooterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Form

> Source: [Form](src/ActOn/Api/Form.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetClassicFormUrls(GetClassicFormUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the promotional URLs associated with the specified form, by form ID. To get a listing of forms in an account with their associated IDs, use the Get Forms List API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Form.GetClassicFormUrls(new GetClassicFormUrlsRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetClassicFormUrlsRequest](src/ActOn/Requests/Form/GetClassicFormUrlsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Api1FormResponse&gt;&gt; GetFormList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the forms in your Forms repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Form.GetFormList();
    // TODO: Handle 'response' of type IReadOnlyList<Api1FormResponse>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Api1FormResponse](src/ActOn/Models/Api1FormResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1FormReportResponse&gt; GetFormReport(GetFormReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a report on a form by ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Form.GetFormReport(new GetFormReportRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1FormReportResponse
}
catch (ApiException<GetFormReportError> ex)
{
    if (ex.Error.TryGetApi1FormReport400ErrorGetFormReport(out var error))
    {
        // TODO: Handle 'error' of type Api1FormReport400ErrorGetFormReport
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetFormReportRequest](src/ActOn/Requests/Form/GetFormReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1FormReportResponse](src/ActOn/Models/Api1FormReportResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetFormReportError](src/ActOn/Errors/GetFormReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Header

> Source: [Header](src/ActOn/Api/Header.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddAHeader(AddAHeaderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a new header to your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Header.AddAHeader(new AddAHeaderRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddAHeaderRequest](src/ActOn/Requests/Header/AddAHeaderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAHeader(DeleteAHeaderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete the specified header from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Header.DeleteAHeader(new DeleteAHeaderRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAHeaderRequest](src/ActOn/Requests/Header/DeleteAHeaderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAHeader(GetAHeaderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the specified header from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Header.GetAHeader(new GetAHeaderRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAHeaderRequest](src/ActOn/Requests/Header/GetAHeaderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetHeaderList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of headers in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Header.GetHeaderList();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateAHeader(UpdateAHeaderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the specified header.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Header.UpdateAHeader(new UpdateAHeaderRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAHeaderRequest](src/ActOn/Requests/Header/UpdateAHeaderRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Image

> Source: [Image](src/ActOn/Api/Image.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; AddAnImage(AddAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a new image to your account.
NOTE: This is a "multipart/form-data" post.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Image.AddAnImage(new AddAnImageRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<AddAnImageError> ex)
{
    if (ex.Error.TryGetApi1Image400ErrorAddAnImage(out var error))
    {
        // TODO: Handle 'error' of type Api1Image400ErrorAddAnImage
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddAnImageRequest](src/ActOn/Requests/Image/AddAnImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddAnImageError](src/ActOn/Errors/AddAnImageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1ImageResponseDeleteAnImage&gt; DeleteAnImage(DeleteAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an image (by id) from your account. To obtain a list of all images in the account the associated ids, use Get image list

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Image.DeleteAnImage(new DeleteAnImageRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1ImageResponseDeleteAnImage
}
catch (ApiException<DeleteAnImageError> ex)
{
    if (ex.Error.TryGetApi1Image404ErrorDeleteAnImage(out var error))
    {
        // TODO: Handle 'error' of type Api1Image404ErrorDeleteAnImage
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnImageRequest](src/ActOn/Requests/Image/DeleteAnImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1ImageResponseDeleteAnImage](src/ActOn/Models/Api1ImageResponseDeleteAnImage.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteAnImageError](src/ActOn/Errors/DeleteAnImageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1ImageResponseGetAnImage&gt; GetAnImage(GetAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the image, specified by Act-On id, from the account. To obtain a list of all images in the account the associated ids, use Get image list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Image.GetAnImage(new GetAnImageRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1ImageResponseGetAnImage
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAnImageRequest](src/ActOn/Requests/Image/GetAnImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1ImageResponseGetAnImage](src/ActOn/Models/Api1ImageResponseGetAnImage.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Api1ImageResponse&gt;&gt; GetImageList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the images in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Image.GetImageList();
    // TODO: Handle 'response' of type IReadOnlyList<Api1ImageResponse>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Api1ImageResponse](src/ActOn/Models/Api1ImageResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; UpdateAnImage(UpdateAnImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Replace an existing image in the image repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Image.UpdateAnImage(new UpdateAnImageRequest { Id = "some example string" });
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnImageRequest](src/ActOn/Requests/Image/UpdateAnImageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ListApi

> Source: [ListApi](src/ActOn/Api/ListApi.cs)

<details>
<summary><code>Task&lt;Api1ListRecordResponseAddAContact&gt; AddAContact(AddAContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a contact record to the specified list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.AddAContact(new AddAContactRequest { Listid = "some example string" });
    // TODO: Handle 'response' of type Api1ListRecordResponseAddAContact
}
catch (ApiException<AddAContactError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddAContactRequest](src/ActOn/Requests/ListApi/AddAContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1ListRecordResponseAddAContact](src/ActOn/Models/Api1ListRecordResponseAddAContact.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddAContactError](src/ActOn/Errors/AddAContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CreateANewList(CreateANewListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a new list in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.CreateANewList(new CreateANewListRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateANewListRequest](src/ActOn/Requests/ListApi/CreateANewListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1ListRecordResponse&gt; DeleteAContact(DeleteAContactRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove the specified contact record from the specified list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.DeleteAContact(new DeleteAContactRequest
    {
        Listid = "some example string",
        Recordid = "some example string",
    });
    // TODO: Handle 'response' of type Api1ListRecordResponse
}
catch (ApiException<DeleteAContactError> ex)
{
    if (ex.Error.TryGetApi1ListRecord400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1ListRecord400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAContactRequest](src/ActOn/Requests/ListApi/DeleteAContactRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1ListRecordResponse](src/ActOn/Models/Api1ListRecordResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteAContactError](src/ActOn/Errors/DeleteAContactError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAList(DeleteAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete the specified list from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.DeleteAList(new DeleteAListRequest { Listid = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAListRequest](src/ActOn/Requests/ListApi/DeleteAListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1ListRecordResponseDeleteRecordsFromAList&gt; DeleteRecordsFromAList(DeleteRecordsFromAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete multiple records from the specified list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.DeleteRecordsFromAList(new DeleteRecordsFromAListRequest
    {
        Listid = "some example string",
    });
    // TODO: Handle 'response' of type Api1ListRecordResponseDeleteRecordsFromAList
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRecordsFromAListRequest](src/ActOn/Requests/ListApi/DeleteRecordsFromAListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1ListRecordResponseDeleteRecordsFromAList](src/ActOn/Models/Api1ListRecordResponseDeleteRecordsFromAList.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1ListResponse&gt; DownloadList(DownloadListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get listing of lists

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.DownloadList(new DownloadListRequest { Listid = "some example string" });
    // TODO: Handle 'response' of type Api1ListResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DownloadListRequest](src/ActOn/Requests/ListApi/DownloadListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1ListResponse](src/ActOn/Models/Api1ListResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactFromListBasedOnCookieIdOrEMail(GetContactFromListBasedOnCookieIdOrEMailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a contact record from a list based on a cookie ID and/or email address.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.GetContactFromListBasedOnCookieIdOrEMail(
        new GetContactFromListBasedOnCookieIdOrEMailRequest { Listid = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactFromListBasedOnCookieIdOrEMailError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactFromListBasedOnCookieIdOrEMailRequest](src/ActOn/Requests/ListApi/GetContactFromListBasedOnCookieIdOrEMailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactFromListBasedOnCookieIdOrEMailError](src/ActOn/Errors/GetContactFromListBasedOnCookieIdOrEMailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactHistoryAndScore(GetContactHistoryAndScoreRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Download a contact record from your account.
For information about how to get a contact record when you do not know the record's recID and only have their email address, please review question #8 on our API FAQ

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.GetContactHistoryAndScore(new GetContactHistoryAndScoreRequest
    {
        Listid = "some example string",
        Recordid = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactHistoryAndScoreRequest](src/ActOn/Requests/ListApi/GetContactHistoryAndScoreRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;string&gt;&gt; GetContactRecord(GetContactRecordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Download a contact record from your account.
For information about how to get a contact record when you do not know the record's recID and only have their email address, please review question #8 on our API FAQ

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.GetContactRecord(new GetContactRecordRequest
    {
        Listid = "some example string",
        Recordid = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<string>
}
catch (ApiException<GetContactRecordError> ex)
{
    if (ex.Error.TryGetApi1ListRecord400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1ListRecord400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactRecordRequest](src/ActOn/Requests/ListApi/GetContactRecordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;string&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactRecordError](src/ActOn/Errors/GetContactRecordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactRecordIdBasedOnCookieValue(GetContactRecordIdBasedOnCookieValueRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a contact record ID from your account based on a cookie ID.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.GetContactRecordIdBasedOnCookieValue(
        new GetContactRecordIdBasedOnCookieValueRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactRecordIdBasedOnCookieValueRequest](src/ActOn/Requests/ListApi/GetContactRecordIdBasedOnCookieValueRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetHardBounceList(GetHardBounceListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of hard bounces associated with the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.GetHardBounceList(new GetHardBounceListRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetHardBounceListRequest](src/ActOn/Requests/ListApi/GetHardBounceListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; GetListOfActOnAssets(GetListOfActOnAssetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get listing of lists

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.GetListOfActOnAssets(new GetListOfActOnAssetsRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetListOfActOnAssetsRequest](src/ActOn/Requests/ListApi/GetListOfActOnAssetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1ListStatusResponse&gt; GetListUploadStatus(GetListUploadStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Check on the status of a list upload.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.GetListUploadStatus(new GetListUploadStatusRequest
    {
        Jobid = "some example string",
    });
    // TODO: Handle 'response' of type Api1ListStatusResponse
}
catch (ApiException<GetListUploadStatusError> ex)
{
    if (ex.Error.TryGetApi1ListStatus400ErrorGetListUploadStatus(out var error))
    {
        // TODO: Handle 'error' of type Api1ListStatus400ErrorGetListUploadStatus
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetListUploadStatusRequest](src/ActOn/Requests/ListApi/GetListUploadStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1ListStatusResponse](src/ActOn/Models/AnyOf/Api1ListStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetListUploadStatusError](src/ActOn/Errors/GetListUploadStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetOptOutList(GetOptOutListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of spam complaints from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.GetOptOutList(new GetOptOutListRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetOptOutListRequest](src/ActOn/Requests/ListApi/GetOptOutListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetRejectedRecordsFromAnUpload(GetRejectedRecordsFromAnUploadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Download CSV file containing rejected upload records.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ListApi.GetRejectedRecordsFromAnUpload(new GetRejectedRecordsFromAnUploadRequest());
}
catch (ApiException<GetRejectedRecordsFromAnUploadError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRejectedRecordsFromAnUploadRequest](src/ActOn/Requests/ListApi/GetRejectedRecordsFromAnUploadRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetRejectedRecordsFromAnUploadError](src/ActOn/Errors/GetRejectedRecordsFromAnUploadError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetSpamComplaintList(GetSpamComplaintListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of spam complaints from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.GetSpamComplaintList(new GetSpamComplaintListRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSpamComplaintListRequest](src/ActOn/Requests/ListApi/GetSpamComplaintListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveOptOuts1(RemoveOptOuts1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.RemoveOptOuts1(new RemoveOptOuts1Request());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveOptOuts1Request](src/ActOn/Requests/ListApi/RemoveOptOuts1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1ListRecordResponse&gt; UpdateAContactByRecordId(UpdateAContactByRecordIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the specified contact record in the specified list.
NOTE: This only updates the identified record in list that you specify.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.UpdateAContactByRecordId(new UpdateAContactByRecordIdRequest
    {
        Listid = "some example string",
        Recordid = "some example string",
    });
    // TODO: Handle 'response' of type Api1ListRecordResponse
}
catch (ApiException<UpdateAContactByRecordIdError> ex)
{
    if (ex.Error.TryGetApi1ListRecord400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1ListRecord400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAContactByRecordIdRequest](src/ActOn/Requests/ListApi/UpdateAContactByRecordIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1ListRecordResponse](src/ActOn/Models/Api1ListRecordResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateAContactByRecordIdError](src/ActOn/Errors/UpdateAContactByRecordIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateOptoutList(UpdateOptoutListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update or Merge to an existing optout list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.UpdateOptoutList(new UpdateOptoutListRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOptoutListRequest](src/ActOn/Requests/ListApi/UpdateOptoutListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1ListResponseUpdateOrMergeAList&gt; UpdateOrMergeAList(UpdateOrMergeAListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update or Merge to an existing Act-On list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.UpdateOrMergeAList(new UpdateOrMergeAListRequest
    {
        Listid = "some example string",
    });
    // TODO: Handle 'response' of type Api1ListResponseUpdateOrMergeAList
}
catch (ApiException<UpdateOrMergeAListError> ex)
{
    if (ex.Error.TryGetApi1ListResponseUpdateOrMergeAListOneOf(out var error))
    {
        // TODO: Handle 'error' of type Api1ListResponseUpdateOrMergeAListOneOf
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateOrMergeAListRequest](src/ActOn/Requests/ListApi/UpdateOrMergeAListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1ListResponseUpdateOrMergeAList](src/ActOn/Models/Api1ListResponseUpdateOrMergeAList.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateOrMergeAListError](src/ActOn/Errors/UpdateOrMergeAListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpsertAContactRecordByEmail(UpsertAContactRecordByEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing record or insert a new contact record using the email address that you specify using the following logic:
If the email address exists in the list, only the first record matching that email address is updated with the data you provide.

If the email address is not already in the list, a new record is added.

Please take note that this means that any duplicate records are NOT updated.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ListApi.UpsertAContactRecordByEmail(new UpsertAContactRecordByEmailRequest
    {
        Listid = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpsertAContactRecordByEmailRequest](src/ActOn/Requests/ListApi/UpsertAContactRecordByEmailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Logo

> Source: [Logo](src/ActOn/Api/Logo.cs)

<details>
<summary><code>Task&lt;Api1LogoResponseWithStatus&gt; AddALogo(AddALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a logo image file or URL to your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Logo.AddALogo(new AddALogoRequest());
    // TODO: Handle 'response' of type Api1LogoResponseWithStatus
}
catch (ApiException<AddALogoError> ex)
{
    if (ex.Error.TryGetApi1Logo400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1Logo400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddALogoRequest](src/ActOn/Requests/Logo/AddALogoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1LogoResponseWithStatus](src/ActOn/Models/Api1LogoResponseWithStatus.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddALogoError](src/ActOn/Errors/AddALogoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1LogoResponseDeleteALogo&gt; DeleteALogo(DeleteALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete the specified logo from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Logo.DeleteALogo(new DeleteALogoRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1LogoResponseDeleteALogo
}
catch (ApiException<DeleteALogoError> ex)
{
    if (ex.Error.TryGetApi1Logo404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1Logo404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteALogoRequest](src/ActOn/Requests/Logo/DeleteALogoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1LogoResponseDeleteALogo](src/ActOn/Models/Api1LogoResponseDeleteALogo.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteALogoError](src/ActOn/Errors/DeleteALogoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1LogoResponseGetALogo&gt; GetALogo(GetALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the specified logo from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Logo.GetALogo(new GetALogoRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1LogoResponseGetALogo
}
catch (ApiException<GetALogoError> ex)
{
    if (ex.Error.TryGetApi1Logo404ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1Logo404ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetALogoRequest](src/ActOn/Requests/Logo/GetALogoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1LogoResponseGetALogo](src/ActOn/Models/Api1LogoResponseGetALogo.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetALogoError](src/ActOn/Errors/GetALogoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1LogoResponse&gt; GetLogoList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the logos in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Logo.GetLogoList();
    // TODO: Handle 'response' of type Api1LogoResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1LogoResponse](src/ActOn/Models/Api1LogoResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1LogoResponseWithStatus&gt; UpdateALogo(UpdateALogoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the information for an existing logo in your logo repository.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Logo.UpdateALogo(new UpdateALogoRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1LogoResponseWithStatus
}
catch (ApiException<UpdateALogoError> ex)
{
    if (ex.Error.TryGetApi1Logo400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1Logo400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateALogoRequest](src/ActOn/Requests/Logo/UpdateALogoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1LogoResponseWithStatus](src/ActOn/Models/Api1LogoResponseWithStatus.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateALogoError](src/ActOn/Errors/UpdateALogoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Media

> Source: [Media](src/ActOn/Api/Media.cs)

<details>
<summary><code>Task&lt;Api1MediaResponseWithStatus&gt; AddAMediaFile(AddAMediaFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a media file to your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Media.AddAMediaFile(new AddAMediaFileRequest());
    // TODO: Handle 'response' of type Api1MediaResponseWithStatus
}
catch (ApiException<AddAMediaFileError> ex)
{
    if (ex.Error.TryGetApi1Media403ErrorAddAMediaFile(out var error))
    {
        // TODO: Handle 'error' of type Api1Media403ErrorAddAMediaFile
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddAMediaFileRequest](src/ActOn/Requests/Media/AddAMediaFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1MediaResponseWithStatus](src/ActOn/Models/Api1MediaResponseWithStatus.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddAMediaFileError](src/ActOn/Errors/AddAMediaFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1MediaResponseDeleteAMediaObject&gt; DeleteAMediaObject(DeleteAMediaObjectRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a media file from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Media.DeleteAMediaObject(new DeleteAMediaObjectRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1MediaResponseDeleteAMediaObject
}
catch (ApiException<DeleteAMediaObjectError> ex)
{
    if (ex.Error.TryGetApi1Media404ErrorDeleteAMediaObject(out var error))
    {
        // TODO: Handle 'error' of type Api1Media404ErrorDeleteAMediaObject
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAMediaObjectRequest](src/ActOn/Requests/Media/DeleteAMediaObjectRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1MediaResponseDeleteAMediaObject](src/ActOn/Models/Api1MediaResponseDeleteAMediaObject.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteAMediaObjectError](src/ActOn/Errors/DeleteAMediaObjectError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Api1MediaReportTimelineResponse&gt;&gt; GetAMediaTimelineReport(GetAMediaTimelineReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a timeline report for specified media.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Media.GetAMediaTimelineReport(new GetAMediaTimelineReportRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Api1MediaReportTimelineResponse>
}
catch (ApiException<GetAMediaTimelineReportError> ex)
{
    if (ex.Error.TryGetApi1MediaReportTimeline400ErrorGetAMediaTimelineReport(out var error))
    {
        // TODO: Handle 'error' of type Api1MediaReportTimeline400ErrorGetAMediaTimelineReport
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAMediaTimelineReportRequest](src/ActOn/Requests/Media/GetAMediaTimelineReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Api1MediaReportTimelineResponse](src/ActOn/Models/Api1MediaReportTimelineResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetAMediaTimelineReportError](src/ActOn/Errors/GetAMediaTimelineReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Api1MediaReportViewsResponse&gt;&gt; GetAMediaViewReport(GetAMediaViewReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a media view report from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Media.GetAMediaViewReport(new GetAMediaViewReportRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<Api1MediaReportViewsResponse>
}
catch (ApiException<GetAMediaViewReportError> ex)
{
    if (ex.Error.TryGetApi1MediaReportViews400ErrorGetAMediaViewReport(out var error))
    {
        // TODO: Handle 'error' of type Api1MediaReportViews400ErrorGetAMediaViewReport
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAMediaViewReportRequest](src/ActOn/Requests/Media/GetAMediaViewReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Api1MediaReportViewsResponse](src/ActOn/Models/Api1MediaReportViewsResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetAMediaViewReportError](src/ActOn/Errors/GetAMediaViewReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1MediaResponseGetMediaFile&gt; GetMediaFile(GetMediaFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a path to the specified media file that was previously added to your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Media.GetMediaFile(new GetMediaFileRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1MediaResponseGetMediaFile
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMediaFileRequest](src/ActOn/Requests/Media/GetMediaFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1MediaResponseGetMediaFile](src/ActOn/Models/Api1MediaResponseGetMediaFile.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Api1MediaResponse&gt;&gt; GetMediaList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a listing of media objects stored in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Media.GetMediaList();
    // TODO: Handle 'response' of type IReadOnlyList<Api1MediaResponse>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Api1MediaResponse](src/ActOn/Models/Api1MediaResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetMediaMessageReport(GetMediaMessageReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a media message report from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Media.GetMediaMessageReport(new GetMediaMessageReportRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMediaMessageReportRequest](src/ActOn/Requests/Media/GetMediaMessageReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1MediaReportResponse&gt; GetMediaReport(GetMediaReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a report on the specified media from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Media.GetMediaReport(new GetMediaReportRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1MediaReportResponse
}
catch (ApiException<GetMediaReportError> ex)
{
    if (ex.Error.TryGetApi1MediaReport400ErrorGetMediaReport(out var error))
    {
        // TODO: Handle 'error' of type Api1MediaReport400ErrorGetMediaReport
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMediaReportRequest](src/ActOn/Requests/Media/GetMediaReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1MediaReportResponse](src/ActOn/Models/Api1MediaReportResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetMediaReportError](src/ActOn/Errors/GetMediaReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1MediaResponseWithStatus&gt; UpdateMediaFile(UpdateMediaFileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update/replace an existing media file in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Media.UpdateMediaFile(new UpdateMediaFileRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1MediaResponseWithStatus
}
catch (ApiException<UpdateMediaFileError> ex)
{
    if (ex.Error.TryGetApi1Media400ErrorUpdateMediaFile(out var error))
    {
        // TODO: Handle 'error' of type Api1Media400ErrorUpdateMediaFile
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateMediaFileRequest](src/ActOn/Requests/Media/UpdateMediaFileRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1MediaResponseWithStatus](src/ActOn/Models/Api1MediaResponseWithStatus.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateMediaFileError](src/ActOn/Errors/UpdateMediaFileError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Medialink

> Source: [Medialink](src/ActOn/Api/Medialink.cs)

<details>
<summary><code>Task&lt;JsonElement&gt; AddAMediaLink(AddAMediaLinkRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a new URL as a trackable link in your media library.
NOTE: This is a "x-www-form-urlencoded" post

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Medialink.AddAMediaLink(new AddAMediaLinkRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<AddAMediaLinkError> ex)
{
    if (ex.Error.TryGetApi1Medialink400ErrorAddAMediaLink(out var error))
    {
        // TODO: Handle 'error' of type Api1Medialink400ErrorAddAMediaLink
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddAMediaLinkRequest](src/ActOn/Requests/Medialink/AddAMediaLinkRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddAMediaLinkError](src/ActOn/Errors/AddAMediaLinkError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Message

> Source: [Message](src/ActOn/Api/Message.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddNewTemplateOrDraftMessage(AddNewTemplateOrDraftMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add a draft message or template message to your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.AddNewTemplateOrDraftMessage(new AddNewTemplateOrDraftMessageRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddNewTemplateOrDraftMessageRequest](src/ActOn/Requests/Message/AddNewTemplateOrDraftMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAMessage(DeleteAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a specified message or template.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.DeleteAMessage(new DeleteAMessageRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAMessageRequest](src/ActOn/Requests/Message/DeleteAMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetMessageHtmlContents(GetMessageHtmlContentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the HTML content of a Sent, Draft or Message Template

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.GetMessageHtmlContents(new GetMessageHtmlContentsRequest
    {
        Id = "some example string",
        Recid = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMessageHtmlContentsRequest](src/ActOn/Requests/Message/GetMessageHtmlContentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1MessageResponse&gt; GetMessageList(GetMessageListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use to retrieve a listing of emails by type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.GetMessageList(new GetMessageListRequest());
    // TODO: Handle 'response' of type Api1MessageResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMessageListRequest](src/ActOn/Requests/Message/GetMessageListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1MessageResponse](src/ActOn/Models/Api1MessageResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1MessageReportResponse&gt; GetMessageReport(GetMessageReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a report on the specified message.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.GetMessageReport(new GetMessageReportRequest { Id = "some example string" });
    // TODO: Handle 'response' of type Api1MessageReportResponse
}
catch (ApiException<GetMessageReportError> ex)
{
    if (ex.Error.TryGetApi1MessageReport400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1MessageReport400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMessageReportRequest](src/ActOn/Requests/Message/GetMessageReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1MessageReportResponse](src/ActOn/Models/Api1MessageReportResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetMessageReportError](src/ActOn/Errors/GetMessageReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;JsonElement&gt; GetMessageReportByTimePeriod(GetMessageReportByTimePeriodRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch the message rollup report from your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.GetMessageReportByTimePeriod(new GetMessageReportByTimePeriodRequest());
    // TODO: Handle 'response' of type JsonElement
}
catch (ApiException<GetMessageReportByTimePeriodError> ex)
{
    if (ex.Error.TryGetApi1MessageReport400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1MessageReport400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMessageReportByTimePeriodRequest](src/ActOn/Requests/Message/GetMessageReportByTimePeriodRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>JsonElement</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetMessageReportByTimePeriodError](src/ActOn/Errors/GetMessageReportByTimePeriodError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1MessageReportResponseGetMessageReportDrilldown&gt; GetMessageReportDrilldown(GetMessageReportDrilldownRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a drilldown report for a specific email message.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.GetMessageReportDrilldown(new GetMessageReportDrilldownRequest
    {
        Id = "some example string",
        Drilldown = "some example string",
    });
    // TODO: Handle 'response' of type Api1MessageReportResponseGetMessageReportDrilldown
}
catch (ApiException<GetMessageReportDrilldownError> ex)
{
    if (ex.Error.TryGetApi1MessageReport400ErrorModel(out var error))
    {
        // TODO: Handle 'error' of type Api1MessageReport400ErrorModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetMessageReportDrilldownRequest](src/ActOn/Requests/Message/GetMessageReportDrilldownRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1MessageReportResponseGetMessageReportDrilldown](src/ActOn/Models/Api1MessageReportResponseGetMessageReportDrilldown.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetMessageReportDrilldownError](src/ActOn/Errors/GetMessageReportDrilldownError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ResendAMessage(ResendAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update/resend the specified message.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.ResendAMessage(new ResendAMessageRequest { Msgid = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResendAMessageRequest](src/ActOn/Requests/Message/ResendAMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SendAMessage(SendAMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Send the specified message with a simple HTTP POST to the Email Campaign API.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.SendAMessage(new SendAMessageRequest { Msgid = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SendAMessageError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SendAMessageRequest](src/ActOn/Requests/Message/SendAMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[SendAMessageError](src/ActOn/Errors/SendAMessageError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateTemplateOrDraftMessage(UpdateTemplateOrDraftMessageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing draft message or template in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Message.UpdateTemplateOrDraftMessage(new UpdateTemplateOrDraftMessageRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTemplateOrDraftMessageRequest](src/ActOn/Requests/Message/UpdateTemplateOrDraftMessageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Page

> Source: [Page](src/ActOn/Api/Page.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteLandingPage(DeleteLandingPageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a page

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Page.DeleteLandingPage(new DeleteLandingPageRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteLandingPageRequest](src/ActOn/Requests/Page/DeleteLandingPageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetLandingPage(GetLandingPageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Page.GetLandingPage(new GetLandingPageRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLandingPageRequest](src/ActOn/Requests/Page/GetLandingPageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Api1PageResponse&gt;&gt; GetLandingPageList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of pages in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Page.GetLandingPageList();
    // TODO: Handle 'response' of type IReadOnlyList<Api1PageResponse>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Api1PageResponse](src/ActOn/Models/Api1PageResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;Api1PageReportResponse&gt; GetLandingPageReport(GetLandingPageReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of the pages listed in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Page.GetLandingPageReport(new GetLandingPageReportRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type Api1PageReportResponse
}
catch (ApiException<GetLandingPageReportError> ex)
{
    if (ex.Error.TryGetApi1PageReport400ErrorGetLandingPageReport(out var error))
    {
        // TODO: Handle 'error' of type Api1PageReport400ErrorGetLandingPageReport
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLandingPageReportRequest](src/ActOn/Requests/Page/GetLandingPageReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[Api1PageReportResponse](src/ActOn/Models/Api1PageReportResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetLandingPageReportError](src/ActOn/Errors/GetLandingPageReportError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetLandingPageUrls(GetLandingPageUrlsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the URLs for the specified promotional page.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Page.GetLandingPageUrls(new GetLandingPageUrlsRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetLandingPageUrlsRequest](src/ActOn/Requests/Page/GetLandingPageUrlsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Program

> Source: [Program](src/ActOn/Api/Program.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetListOfPrograms(GetListOfProgramsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get a list of all programs of a specified type.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Program.GetListOfPrograms(new GetListOfProgramsRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetListOfProgramsRequest](src/ActOn/Requests/Program/GetListOfProgramsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Seokeywords

> Source: [Seokeywords](src/ActOn/Api/Seokeywords.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetSeoKeywords(GetSeoKeywordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetch the SEO keywords defined in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Seokeywords.GetSeoKeywords(new GetSeoKeywordsRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSeoKeywordsRequest](src/ActOn/Requests/Seokeywords/GetSeoKeywordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Seoreport

> Source: [Seoreport](src/ActOn/Api/Seoreport.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetANewSeoReport(GetANewSeoReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Run an SEO report on a website that you specify.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Seoreport.GetANewSeoReport(new GetANewSeoReportRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetANewSeoReportRequest](src/ActOn/Requests/Seoreport/GetANewSeoReportRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Subscription

> Source: [Subscription](src/ActOn/Api/Subscription.cs)

<details>
<summary><code>Task GetSubscriptionCategories(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the subscription categories defined in the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Subscription.GetSubscriptionCategories();
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetSubscriptionOptOutsByCategory(GetSubscriptionOptOutsByCategoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Download list of records specifically opted out of a specific category

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscription.GetSubscriptionOptOutsByCategory(
        new GetSubscriptionOptOutsByCategoryRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSubscriptionOptOutsByCategoryRequest](src/ActOn/Requests/Subscription/GetSubscriptionOptOutsByCategoryRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SetMultipleSubscriptionsByEmailAddress(SetMultipleSubscriptionsByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add/remove individual records from a subscription category by email address.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscription.SetMultipleSubscriptionsByEmailAddress(
        new SetMultipleSubscriptionsByEmailAddressRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SetMultipleSubscriptionsByEmailAddressRequest](src/ActOn/Requests/Subscription/SetMultipleSubscriptionsByEmailAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateSubscriptionByEmail(UpdateSubscriptionByEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add/remove individual records from a subscription category by email address.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Subscription.UpdateSubscriptionByEmail(new UpdateSubscriptionByEmailRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSubscriptionByEmailRequest](src/ActOn/Requests/Subscription/UpdateSubscriptionByEmailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Token

> Source: [Token](src/ActOn/Api/Token.cs)

<details>
<summary><code>Task&lt;TokenGrantTypePasswordResponse&gt; GrantTypePassword(GrantTypePasswordRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Use Username and password to get access token and refresh token

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Token.GrantTypePassword(new GrantTypePasswordRequest
    {
        Username = "some example string",
        Password = "some example string",
        ClientId = "some example string",
        ClientSecret = "some example string",
    });
    // TODO: Handle 'response' of type TokenGrantTypePasswordResponse
}
catch (ApiException<GrantTypePasswordError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GrantTypePasswordRequest](src/ActOn/Requests/Token/GrantTypePasswordRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[TokenGrantTypePasswordResponse](src/ActOn/Models/TokenGrantTypePasswordResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GrantTypePasswordError](src/ActOn/Errors/GrantTypePasswordError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GrantTypePasswordScott(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Token.GrantTypePasswordScott();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GrantTypePasswordScottError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GrantTypePasswordScottError](src/ActOn/Errors/GrantTypePasswordScottError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Ucl

> Source: [Ucl](src/ActOn/Api/Ucl.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddASingleContactToTheActOnContactsList(AddASingleContactToTheActOnContactsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.AddASingleContactToTheActOnContactsList(
        new AddASingleContactToTheActOnContactsListRequest
        {
            AccountId = "some example string",
            CreateContactMethod = CreateContactMethod.Email,
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddASingleContactToTheActOnContactsListError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddASingleContactToTheActOnContactsListRequest](src/ActOn/Requests/Ucl/AddASingleContactToTheActOnContactsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddASingleContactToTheActOnContactsListError](src/ActOn/Errors/AddASingleContactToTheActOnContactsListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddContactsToADirectSelectSegment(AddContactsToADirectSelectSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.AddContactsToADirectSelectSegment(new AddContactsToADirectSelectSegmentRequest
    {
        AccountId = "some example string",
        SegmentId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddContactsToADirectSelectSegmentError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddContactsToADirectSelectSegmentRequest](src/ActOn/Requests/Ucl/AddContactsToADirectSelectSegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddContactsToADirectSelectSegmentError](src/ActOn/Errors/AddContactsToADirectSelectSegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; AddContactsToADirectSelectSegmentByExternalId(AddContactsToADirectSelectSegmentByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.AddContactsToADirectSelectSegmentByExternalId(
        new AddContactsToADirectSelectSegmentByExternalIdRequest
        {
            AccountId = "some example string",
            SegmentId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<AddContactsToADirectSelectSegmentByExternalIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddContactsToADirectSelectSegmentByExternalIdRequest](src/ActOn/Requests/Ucl/AddContactsToADirectSelectSegmentByExternalIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddContactsToADirectSelectSegmentByExternalIdError](src/ActOn/Errors/AddContactsToADirectSelectSegmentByExternalIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UclV2SchemaFieldResponse&gt; AddField(AddFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.AddField(new AddFieldRequest
    {
        AccountId = "some example string",
        Body = new UclV2SchemaFieldRequest { Name = "New Text Column", Type = TypeEnum.Text },
    });
    // TODO: Handle 'response' of type UclV2SchemaFieldResponse
}
catch (ApiException<AddFieldError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddFieldRequest](src/ActOn/Requests/Ucl/AddFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UclV2SchemaFieldResponse](src/ActOn/Models/AnyOf/UclV2SchemaFieldResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[AddFieldError](src/ActOn/Errors/AddFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UclV2SegmentResponse&gt; CreateASegment(CreateASegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.CreateASegment(new CreateASegmentRequest
    {
        AccountId = 1,
        Body = new UclV2SegmentRequest
        {
            Name = "DS Segment Name",
            ParentId = "l-unified-contacts",
            Type = TypeUclV2SegmentRequest.DirectSelect,
        },
    });
    // TODO: Handle 'response' of type UclV2SegmentResponse
}
catch (ApiException<CreateASegmentError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateASegmentRequest](src/ActOn/Requests/Ucl/CreateASegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UclV2SegmentResponse](src/ActOn/Models/UclV2SegmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[CreateASegmentError](src/ActOn/Errors/CreateASegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UclV2ImportDefinitionResponse&gt; CreateAnImportDefinition(CreateAnImportDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.CreateAnImportDefinition(new CreateAnImportDefinitionRequest { AccountId = 1 });
    // TODO: Handle 'response' of type UclV2ImportDefinitionResponse
}
catch (ApiException<CreateAnImportDefinitionError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAnImportDefinitionRequest](src/ActOn/Requests/Ucl/CreateAnImportDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UclV2ImportDefinitionResponse](src/ActOn/Models/UclV2ImportDefinitionResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[CreateAnImportDefinitionError](src/ActOn/Errors/CreateAnImportDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteContactInTheActOnContactsListByEmailAddress(DeleteContactInTheActOnContactsListByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.DeleteContactInTheActOnContactsListByEmailAddress(
        new DeleteContactInTheActOnContactsListByEmailAddressRequest
        {
            AccountId = "some example string",
            EmailAddress = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteContactInTheActOnContactsListByEmailAddressError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContactInTheActOnContactsListByEmailAddressRequest](src/ActOn/Requests/Ucl/DeleteContactInTheActOnContactsListByEmailAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteContactInTheActOnContactsListByEmailAddressError](src/ActOn/Errors/DeleteContactInTheActOnContactsListByEmailAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;bool&gt; DeleteContactInTheActOnContactsListByExternalidAndObjectType(DeleteContactInTheActOnContactsListByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.DeleteContactInTheActOnContactsListByExternalidAndObjectType(
        new DeleteContactInTheActOnContactsListByExternalidAndObjectTypeRequest
        {
            AccountId = "some example string",
            ExternalId = "some example string",
            ObjectType = "some example string",
        });
    // TODO: Handle 'response' of type bool
}
catch (ApiException<DeleteContactInTheActOnContactsListByExternalidAndObjectTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContactInTheActOnContactsListByExternalidAndObjectTypeRequest](src/ActOn/Requests/Ucl/DeleteContactInTheActOnContactsListByExternalidAndObjectTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>bool</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteContactInTheActOnContactsListByExternalidAndObjectTypeError](src/ActOn/Errors/DeleteContactInTheActOnContactsListByExternalidAndObjectTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteContactsInTheActOnContactsListByEmails(DeleteContactsInTheActOnContactsListByEmailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.DeleteContactsInTheActOnContactsListByEmails(
        new DeleteContactsInTheActOnContactsListByEmailsRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteContactsInTheActOnContactsListByEmailsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContactsInTheActOnContactsListByEmailsRequest](src/ActOn/Requests/Ucl/DeleteContactsInTheActOnContactsListByEmailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteContactsInTheActOnContactsListByEmailsError](src/ActOn/Errors/DeleteContactsInTheActOnContactsListByEmailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteContactsInTheActOnContactsListByIds(DeleteContactsInTheActOnContactsListByIdsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.DeleteContactsInTheActOnContactsListByIds(
        new DeleteContactsInTheActOnContactsListByIdsRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteContactsInTheActOnContactsListByIdsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteContactsInTheActOnContactsListByIdsRequest](src/ActOn/Requests/Ucl/DeleteContactsInTheActOnContactsListByIdsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteContactsInTheActOnContactsListByIdsError](src/ActOn/Errors/DeleteContactsInTheActOnContactsListByIdsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteField(DeleteFieldRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.DeleteField(new DeleteFieldRequest
    {
        AccountId = "some example string",
        FieldId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFieldError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFieldRequest](src/ActOn/Requests/Ucl/DeleteFieldRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteFieldError](src/ActOn/Errors/DeleteFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteImportDefinitionById(DeleteImportDefinitionByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.DeleteImportDefinitionById(new DeleteImportDefinitionByIdRequest
    {
        AccountId = "some example string",
        ImportDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteImportDefinitionByIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteImportDefinitionByIdRequest](src/ActOn/Requests/Ucl/DeleteImportDefinitionByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteImportDefinitionByIdError](src/ActOn/Errors/DeleteImportDefinitionByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteSegment(DeleteSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.DeleteSegment(new DeleteSegmentRequest
    {
        AccountId = "some example string",
        SegmentId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteSegmentError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSegmentRequest](src/ActOn/Requests/Ucl/DeleteSegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[DeleteSegmentError](src/ActOn/Errors/DeleteSegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAllScoresForAContactByEmailAddress(GetAllScoresForAContactByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetAllScoresForAContactByEmailAddress(
        new GetAllScoresForAContactByEmailAddressRequest
        {
            AccountId = "some example string",
            EmailAddress = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetAllScoresForAContactByEmailAddressError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAllScoresForAContactByEmailAddressRequest](src/ActOn/Requests/Ucl/GetAllScoresForAContactByEmailAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetAllScoresForAContactByEmailAddressError](src/ActOn/Errors/GetAllScoresForAContactByEmailAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAllScoresForAContactByExternalidAndObjectType(GetAllScoresForAContactByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetAllScoresForAContactByExternalidAndObjectType(
        new GetAllScoresForAContactByExternalidAndObjectTypeRequest
        {
            AccountId = "some example string",
            ExternalId = "some example string",
            ObjectType = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetAllScoresForAContactByExternalidAndObjectTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAllScoresForAContactByExternalidAndObjectTypeRequest](src/ActOn/Requests/Ucl/GetAllScoresForAContactByExternalidAndObjectTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetAllScoresForAContactByExternalidAndObjectTypeError](src/ActOn/Errors/GetAllScoresForAContactByExternalidAndObjectTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAllScoresForAContactById(GetAllScoresForAContactByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetAllScoresForAContactById(new GetAllScoresForAContactByIdRequest
    {
        AccountId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetAllScoresForAContactByIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAllScoresForAContactByIdRequest](src/ActOn/Requests/Ucl/GetAllScoresForAContactByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetAllScoresForAContactByIdError](src/ActOn/Errors/GetAllScoresForAContactByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAllSegmentsThatTheContactBelongByEmailAddress(GetAllSegmentsThatTheContactBelongByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetAllSegmentsThatTheContactBelongByEmailAddress(
        new GetAllSegmentsThatTheContactBelongByEmailAddressRequest
        {
            AccountId = "some example string",
            EmailAddress = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetAllSegmentsThatTheContactBelongByEmailAddressError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAllSegmentsThatTheContactBelongByEmailAddressRequest](src/ActOn/Requests/Ucl/GetAllSegmentsThatTheContactBelongByEmailAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetAllSegmentsThatTheContactBelongByEmailAddressError](src/ActOn/Errors/GetAllSegmentsThatTheContactBelongByEmailAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAllSegmentsThatTheContactBelongByExternalidAndObjectType(GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetAllSegmentsThatTheContactBelongByExternalidAndObjectType(
        new GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeRequest
        {
            AccountId = "some example string",
            ExternalId = "some example string",
            ObjectType = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeRequest](src/ActOn/Requests/Ucl/GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeError](src/ActOn/Errors/GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetAllSegmentsThatTheContactBelongById(GetAllSegmentsThatTheContactBelongByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetAllSegmentsThatTheContactBelongById(
        new GetAllSegmentsThatTheContactBelongByIdRequest
        {
            AccountId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetAllSegmentsThatTheContactBelongByIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAllSegmentsThatTheContactBelongByIdRequest](src/ActOn/Requests/Ucl/GetAllSegmentsThatTheContactBelongByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetAllSegmentsThatTheContactBelongByIdError](src/ActOn/Errors/GetAllSegmentsThatTheContactBelongByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactHistoryByEmailAddress(GetContactHistoryByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactHistoryByEmailAddress(new GetContactHistoryByEmailAddressRequest
    {
        AccountId = "some example string",
        EmailAddress = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactHistoryByEmailAddressError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactHistoryByEmailAddressRequest](src/ActOn/Requests/Ucl/GetContactHistoryByEmailAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactHistoryByEmailAddressError](src/ActOn/Errors/GetContactHistoryByEmailAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactHistoryByExternalidAndObjectType(GetContactHistoryByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactHistoryByExternalidAndObjectType(
        new GetContactHistoryByExternalidAndObjectTypeRequest
        {
            AccountId = "some example string",
            ExternalId = "some example string",
            ObjectType = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactHistoryByExternalidAndObjectTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactHistoryByExternalidAndObjectTypeRequest](src/ActOn/Requests/Ucl/GetContactHistoryByExternalidAndObjectTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactHistoryByExternalidAndObjectTypeError](src/ActOn/Errors/GetContactHistoryByExternalidAndObjectTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactHistoryById(GetContactHistoryByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactHistoryById(new GetContactHistoryByIdRequest
    {
        AccountId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactHistoryByIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactHistoryByIdRequest](src/ActOn/Requests/Ucl/GetContactHistoryByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactHistoryByIdError](src/ActOn/Errors/GetContactHistoryByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactInTheActOnContactsListByCookieId(GetContactInTheActOnContactsListByCookieIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactInTheActOnContactsListByCookieId(
        new GetContactInTheActOnContactsListByCookieIdRequest
        {
            AccountId = "some example string",
            CookieId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactInTheActOnContactsListByCookieIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactInTheActOnContactsListByCookieIdRequest](src/ActOn/Requests/Ucl/GetContactInTheActOnContactsListByCookieIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactInTheActOnContactsListByCookieIdError](src/ActOn/Errors/GetContactInTheActOnContactsListByCookieIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactInTheActOnContactsListByExternalidAndObjectType(GetContactInTheActOnContactsListByExternalidAndObjectTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactInTheActOnContactsListByExternalidAndObjectType(
        new GetContactInTheActOnContactsListByExternalidAndObjectTypeRequest
        {
            AccountId = "some example string",
            ExternalId = "some example string",
            ObjectType = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactInTheActOnContactsListByExternalidAndObjectTypeError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactInTheActOnContactsListByExternalidAndObjectTypeRequest](src/ActOn/Requests/Ucl/GetContactInTheActOnContactsListByExternalidAndObjectTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactInTheActOnContactsListByExternalidAndObjectTypeError](src/ActOn/Errors/GetContactInTheActOnContactsListByExternalidAndObjectTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactInTheActOnContactsListById(GetContactInTheActOnContactsListByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactInTheActOnContactsListById(new GetContactInTheActOnContactsListByIdRequest
    {
        AccountId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactInTheActOnContactsListByIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactInTheActOnContactsListByIdRequest](src/ActOn/Requests/Ucl/GetContactInTheActOnContactsListByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactInTheActOnContactsListByIdError](src/ActOn/Errors/GetContactInTheActOnContactsListByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactsFromASegment(GetContactsFromASegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactsFromASegment(new GetContactsFromASegmentRequest
    {
        AccountId = "some example string",
        SegmentId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactsFromASegmentError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactsFromASegmentRequest](src/ActOn/Requests/Ucl/GetContactsFromASegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactsFromASegmentError](src/ActOn/Errors/GetContactsFromASegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactsFromTheActOnContactsList(GetContactsFromTheActOnContactsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactsFromTheActOnContactsList(new GetContactsFromTheActOnContactsListRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactsFromTheActOnContactsListError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactsFromTheActOnContactsListRequest](src/ActOn/Requests/Ucl/GetContactsFromTheActOnContactsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactsFromTheActOnContactsListError](src/ActOn/Errors/GetContactsFromTheActOnContactsListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactsFromTheActOnContactsListByEmailAddress(GetContactsFromTheActOnContactsListByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactsFromTheActOnContactsListByEmailAddress(
        new GetContactsFromTheActOnContactsListByEmailAddressRequest
        {
            AccountId = "some example string",
            EmailAddress = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactsFromTheActOnContactsListByEmailAddressError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactsFromTheActOnContactsListByEmailAddressRequest](src/ActOn/Requests/Ucl/GetContactsFromTheActOnContactsListByEmailAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactsFromTheActOnContactsListByEmailAddressError](src/ActOn/Errors/GetContactsFromTheActOnContactsListByEmailAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturned(GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturned(
        new GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedRequest
        {
            AccountId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedRequest](src/ActOn/Requests/Ucl/GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedError](src/ActOn/Errors/GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetImportDefinitionById(GetImportDefinitionByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetImportDefinitionById(new GetImportDefinitionByIdRequest
    {
        AccountId = "some example string",
        ImportDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetImportDefinitionByIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetImportDefinitionByIdRequest](src/ActOn/Requests/Ucl/GetImportDefinitionByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetImportDefinitionByIdError](src/ActOn/Errors/GetImportDefinitionByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetImportDefinitions(GetImportDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetImportDefinitions(new GetImportDefinitionsRequest
    {
        AccountId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetImportDefinitionsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetImportDefinitionsRequest](src/ActOn/Requests/Ucl/GetImportDefinitionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetImportDefinitionsError](src/ActOn/Errors/GetImportDefinitionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UclV2ImportStatusResponse&gt; GetImportStatus(GetImportStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetImportStatus(new GetImportStatusRequest
    {
        AccountId = "some example string",
        ImportId = "some example string",
    });
    // TODO: Handle 'response' of type UclV2ImportStatusResponse
}
catch (ApiException<GetImportStatusError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetImportStatusRequest](src/ActOn/Requests/Ucl/GetImportStatusRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UclV2ImportStatusResponse](src/ActOn/Models/UclV2ImportStatusResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetImportStatusError](src/ActOn/Errors/GetImportStatusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetSchema(GetSchemaOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetSchema(new GetSchemaOperationRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetSchemaApiError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSchemaOperationRequest](src/ActOn/Requests/Ucl/GetSchemaOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetSchemaApiError](src/ActOn/Errors/GetSchemaApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetSegmentById(GetSegmentByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetSegmentById(new GetSegmentByIdRequest
    {
        AccountId = "some example string",
        SegmentId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetSegmentByIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSegmentByIdRequest](src/ActOn/Requests/Ucl/GetSegmentByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetSegmentByIdError](src/ActOn/Errors/GetSegmentByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetSegments(GetSegmentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.GetSegments(new GetSegmentsRequest { AccountId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GetSegmentsError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetSegmentsRequest](src/ActOn/Requests/Ucl/GetSegmentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[GetSegmentsError](src/ActOn/Errors/GetSegmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UclV2ImportContactsResponse&gt; ImportContacts(ImportContactsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.ImportContacts(new ImportContactsRequest { AccountId = 1, ImportDefinitionId = 1 });
    // TODO: Handle 'response' of type UclV2ImportContactsResponse
}
catch (ApiException<ImportContactsError> ex)
{
    if (ex.Error.TryGetUclV2ImportContacts400ErrorImportContacts(out var error))
    {
        // TODO: Handle 'error' of type UclV2ImportContacts400ErrorImportContacts
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportContactsRequest](src/ActOn/Requests/Ucl/ImportContactsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UclV2ImportContactsResponse](src/ActOn/Models/UclV2ImportContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[ImportContactsError](src/ActOn/Errors/ImportContactsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveContactsFromDirectSelectSegment(RemoveContactsFromDirectSelectSegmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.RemoveContactsFromDirectSelectSegment(
        new RemoveContactsFromDirectSelectSegmentRequest
        {
            AccountId = "some example string",
            SegmentId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveContactsFromDirectSelectSegmentError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveContactsFromDirectSelectSegmentRequest](src/ActOn/Requests/Ucl/RemoveContactsFromDirectSelectSegmentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RemoveContactsFromDirectSelectSegmentError](src/ActOn/Errors/RemoveContactsFromDirectSelectSegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveContactsFromDirectSelectSegmentByEmail(RemoveContactsFromDirectSelectSegmentByEmailRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.RemoveContactsFromDirectSelectSegmentByEmail(
        new RemoveContactsFromDirectSelectSegmentByEmailRequest
        {
            AccountId = "some example string",
            SegmentId = "some example string",
            Email = "some example string",
            Policy = "OLDEST_CONTACT",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveContactsFromDirectSelectSegmentByEmailError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveContactsFromDirectSelectSegmentByEmailRequest](src/ActOn/Requests/Ucl/RemoveContactsFromDirectSelectSegmentByEmailRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RemoveContactsFromDirectSelectSegmentByEmailError](src/ActOn/Errors/RemoveContactsFromDirectSelectSegmentByEmailError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; RemoveContactsFromDirectSelectSegmentByExternalId(RemoveContactsFromDirectSelectSegmentByExternalIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.RemoveContactsFromDirectSelectSegmentByExternalId(
        new RemoveContactsFromDirectSelectSegmentByExternalIdRequest
        {
            AccountId = "some example string",
            SegmentId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RemoveContactsFromDirectSelectSegmentByExternalIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveContactsFromDirectSelectSegmentByExternalIdRequest](src/ActOn/Requests/Ucl/RemoveContactsFromDirectSelectSegmentByExternalIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RemoveContactsFromDirectSelectSegmentByExternalIdError](src/ActOn/Errors/RemoveContactsFromDirectSelectSegmentByExternalIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UclV2UclV2ImportContactsResponse&gt; TestApi(TestApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create one or more users for an account. Each user is sent as an element in a JSON array.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.TestApi(new TestApiRequest { AccountId = 1, ImportDefinitionId = 1 });
    // TODO: Handle 'response' of type UclV2UclV2ImportContactsResponse
}
catch (ApiException<TestApiError> ex)
{
    if (ex.Error.TryGetJsonElement(out var error))
    {
        // TODO: Handle 'error' of type JsonElement
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestApiRequest](src/ActOn/Requests/Ucl/TestApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UclV2UclV2ImportContactsResponse](src/ActOn/Models/UclV2UclV2ImportContactsResponse.cs)</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[TestApiError](src/ActOn/Errors/TestApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateAnImportDefinition(UpdateAnImportDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.UpdateAnImportDefinition(new UpdateAnImportDefinitionRequest
    {
        AccountId = 1,
        ImportDefinitionId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateAnImportDefinitionError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAnImportDefinitionRequest](src/ActOn/Requests/Ucl/UpdateAnImportDefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateAnImportDefinitionError](src/ActOn/Errors/UpdateAnImportDefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatch(UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatch(
        new UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchRequest
        {
            AccountId = "some example string",
            ExternalId = "some example string",
            ObjectType = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchRequest](src/ActOn/Requests/Ucl/UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchError](src/ActOn/Errors/UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateContactInTheActOnContactsListById(UpdateContactInTheActOnContactsListByIdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.UpdateContactInTheActOnContactsListById(
        new UpdateContactInTheActOnContactsListByIdRequest
        {
            AccountId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateContactInTheActOnContactsListByIdError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContactInTheActOnContactsListByIdRequest](src/ActOn/Requests/Ucl/UpdateContactInTheActOnContactsListByIdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateContactInTheActOnContactsListByIdError](src/ActOn/Errors/UpdateContactInTheActOnContactsListByIdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateContactsInTheActOnContactsListByEmailAddress(UpdateContactsInTheActOnContactsListByEmailAddressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.UpdateContactsInTheActOnContactsListByEmailAddress(
        new UpdateContactsInTheActOnContactsListByEmailAddressRequest
        {
            AccountId = "some example string",
            EmailAddress = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateContactsInTheActOnContactsListByEmailAddressError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateContactsInTheActOnContactsListByEmailAddressRequest](src/ActOn/Requests/Ucl/UpdateContactsInTheActOnContactsListByEmailAddressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateContactsInTheActOnContactsListByEmailAddressError](src/ActOn/Errors/UpdateContactsInTheActOnContactsListByEmailAddressError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateFielddefinition(UpdateFielddefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.UpdateFielddefinition(new UpdateFielddefinitionRequest
    {
        AccountId = "some example string",
        FieldId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateFielddefinitionError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFielddefinitionRequest](src/ActOn/Requests/Ucl/UpdateFielddefinitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateFielddefinitionError](src/ActOn/Errors/UpdateFielddefinitionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated(UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Ucl.UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated(
        new UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedRequest
        {
            AccountId = "some example string",
            SegmentId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError> ex)
{
    if (ex.Error.TryGetMapOfJsonElement(out var error))
    {
        // TODO: Handle 'error' of type IReadOnlyDictionary<string, JsonElement>
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedRequest](src/ActOn/Requests/Ucl/UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError](src/ActOn/Errors/UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## User

> Source: [User](src/ActOn/Api/User.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;Api1UserResponse&gt;&gt; CreateNewAccountUser(CreateNewAccountUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create one or more users for an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.User.CreateNewAccountUser(new CreateNewAccountUserRequest());
    // TODO: Handle 'response' of type IReadOnlyList<Api1UserResponse>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateNewAccountUserRequest](src/ActOn/Requests/User/CreateNewAccountUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[Api1UserResponse](src/ActOn/Models/Api1UserResponse.cs)&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAccountUser(DeleteAccountUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete one user from an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.User.DeleteAccountUser(new DeleteAccountUserRequest { Email = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountUserRequest](src/ActOn/Requests/User/DeleteAccountUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteAccountUsers(DeleteAccountUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete one or more users from an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.User.DeleteAccountUsers(new DeleteAccountUsersRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAccountUsersRequest](src/ActOn/Requests/User/DeleteAccountUsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/ActOn/Core/Exceptions/ApiException.cs)&lt;[RawError](src/ActOn/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

