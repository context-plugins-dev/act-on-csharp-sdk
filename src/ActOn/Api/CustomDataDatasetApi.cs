using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ActOn.Core;
using ActOn.Core.Exceptions;
using ActOn.Core.Models;
using ActOn.Core.Request;
using ActOn.Core.Response;
using ActOn.Errors;
using ActOn.Requests.CustomDataDatasetApi;

namespace ActOn.Api;

/// <summary>
/// Custom Data Dataset API
/// </summary>
public sealed class CustomDataDatasetApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomDataDatasetApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Creates a new dataset for a Custom Data schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Creates an empty dataset for a specific Custom Data schema
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CreateDataset(CreateDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/{objectId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("objectId", request.ObjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CreateDatasetError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deletes the dataset based on the provided dataset Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Permanently removes a dataset and all its data
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteDataset(DeleteDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/{objectId}/{identifier}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("objectId", request.ObjectId),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteDatasetError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete records from a dataset based on the provided IDs or ID range
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIdsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteIds(DeleteIdsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/{objectId}/{identifier}/ids"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("objectId", request.ObjectId),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteIdsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieves the details for a dataset using its ID or name
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DescribeDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns detailed information about a dataset
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> DescribeDataset(DescribeDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/{objectId}/{identifier}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("objectId", request.ObjectId),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DescribeDatasetError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Download the report for the provided Job Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetJobReportError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a report for a completed job
    /// </remarks>
    public Task GetJobReport(GetJobReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/report/{jobId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetJobReportError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieve the status for the Job Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetJobStatusError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// If complete and not successful, also retrieves the report download endpoint
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetJobStatus(GetJobStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/status/{jobId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("jobId", request.JobId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetJobStatusError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ingests a CSV or JSON file for a specific dataset or object
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="IngestFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Uploads and processes a data file for the specified dataset
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> IngestFile(IngestFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi(
                "/v1/{accountId}/data/{objectId}/{identifier}/file"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("objectId", request.ObjectId),
                new TemplateParam("identifier", request.Identifier),
            ],
            [
                new Param("ingestMode", request.IngestMode),
                new Param("createNewDataset", request.CreateNewDataset),
                new Param("abortOnInvalidRow", request.AbortOnInvalidRow),
                new Param("description", request.Description),
                new Param("fileType", request.FileType),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(new MultipartParam("file", request.File)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            IngestFileError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Ingests a JSON stream for a specific dataset or object
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="IngestJsonStreamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Processes a JSON data stream for the specified dataset
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> IngestJsonStream(IngestJsonStreamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi(
                "/v1/{accountId}/data/{objectId}/{identifier}/json"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("objectId", request.ObjectId),
                new TemplateParam("identifier", request.Identifier),
            ],
            [
                new Param("ingestMode", request.IngestMode),
                new Param("abortOnInvalidRow", request.AbortOnInvalidRow),
                new Param("description", request.Description),
                new Param("createNewDataset", request.CreateNewDataset),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            IngestJsonStreamError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieves a list of all datasets for the account
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListAllDatasetsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all datasets available for the account
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ListAllDatasets(ListAllDatasetsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/all"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ListAllDatasetsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Retrieves a list of all datasets for a specific schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ListDatasetsBySchemaIdError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all datasets for a specific custom object schema
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ListDatasetsBySchemaId(ListDatasetsBySchemaIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/{objectId}/all"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("objectId", request.ObjectId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ListDatasetsBySchemaIdError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Updates a dataset's name and description
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateDatasetError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Modifies metadata for an existing dataset
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateDataset(UpdateDatasetRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/{objectId}/{identifier}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("objectId", request.ObjectId),
                new TemplateParam("identifier", request.Identifier),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateDatasetError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Validates a file against a schema without ingesting data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ValidateFileError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Checks if a file is valid for the specified schema
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ValidateFile(ValidateFileRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/data/{objectId}/validate"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("objectId", request.ObjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormRequest.Create(
                new MultipartParam("file", request.File),
                new MultipartParam("fileType", request.FileType)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ValidateFileError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
