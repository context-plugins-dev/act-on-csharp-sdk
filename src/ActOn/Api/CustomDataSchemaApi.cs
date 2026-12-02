using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ActOn.Core;
using ActOn.Core.Exceptions;
using ActOn.Core.Models;
using ActOn.Core.Request;
using ActOn.Core.Response;
using ActOn.Errors;
using ActOn.Requests.CustomDataSchemaApi;

namespace ActOn.Api;

/// <summary>
/// Custom Data Schema API
/// </summary>
public sealed class CustomDataSchemaApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomDataSchemaApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Adds fields to Custom Data schemas
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddFieldsError"/> when the server returns an error response.</exception>
    public Task<object> AddFields(AddFieldsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/schema/{objectId}/field"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("objectId", request.ObjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<object>(),
            AddFieldsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Custom Data schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateSchemaError"/> when the server returns an error response.</exception>
    public Task<object> CreateSchema(CreateSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/schema"),
            [new TemplateParam("accountId", request.AccountId)],
            [new Param("dryRun", request.DryRun)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<object>(),
            CreateSchemaError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deletes all Custom Data schemas
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAllSchemasError"/> when the server returns an error response.</exception>
    public Task<object> DeleteAllSchemas(DeleteAllSchemasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/schema/all"),
            [new TemplateParam("accountId", request.AccountId)],
            [new Param("hard", request.Hard)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<object>(),
            DeleteAllSchemasError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deletes fields from Custom Data schemas
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFieldsError"/> when the server returns an error response.</exception>
    public Task<object> DeleteFields(DeleteFieldsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/schema/{objectId}/field"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("objectId", request.ObjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<object>(),
            DeleteFieldsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deletes one Custom Data schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSchemaError"/> when the server returns an error response.</exception>
    public Task<object> DeleteSchema(DeleteSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/schema/{objectId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("objectId", request.ObjectId)],
            [new Param("hard", request.Hard)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<object>(),
            DeleteSchemaError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Returns all Custom Data schemas
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAllSchemasError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get all Custom Data schemas
    /// </remarks>
    public Task<object> GetAllSchemas(GetAllSchemasRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/schema/all"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<object>(),
            GetAllSchemasError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Returns a Custom Data schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSchemaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Custom Data schema
    /// </remarks>
    public Task<object> GetSchema(GetSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/schema/{objectId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("objectId", request.ObjectId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<object>(),
            GetSchemaError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Updates Custom Data schema field properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFieldsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates a Custom Data schema fields basic properties
    /// </remarks>
    public Task<object> UpdateFields(UpdateFieldsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/schema/{objectId}/field"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("objectId", request.ObjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<object>(),
            UpdateFieldsError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Updates a Custom Data schema basic properties
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSchemaError"/> when the server returns an error response.</exception>
    public Task<object> UpdateSchema(UpdateSchemaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/schema/{objectId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("objectId", request.ObjectId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<object>(),
            UpdateSchemaError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
