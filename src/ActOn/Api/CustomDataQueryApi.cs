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
using ActOn.Requests.CustomDataQueryApi;

namespace ActOn.Api;

/// <summary>
/// Custom Data Query API
/// </summary>
public sealed class CustomDataQueryApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CustomDataQueryApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Cache hydration preflight for query performance
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CacheHydrationPreflightError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Performs cache hydration to optimize subsequent query performance
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> CacheHydrationPreflight(CacheHydrationPreflightRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi("/v1/{accountId}/query/joinWithOtherPreflight"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CacheHydrationPreflightError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Internal query data from a custom object dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="InternalQueryDataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Performs an internal query on custom object data with a simple join with Account Object Context
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> InternalQueryData(InternalQueryDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi(
                "/v1/{accountId}/query/{objectId}/{datasetId}/joinWithOtherInternal"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("objectId", request.ObjectId),
                new TemplateParam("datasetId", request.DatasetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            InternalQueryDataError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Query data from a Custom Data dataset
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="QueryDataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Performs a query on Custom Data dataset with a simple join with Account Object Context
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> QueryData(QueryDataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultCustomObjectsServiceCustomDataDatasetApi(
                "/v1/{accountId}/query/{objectId}/{datasetId}/joinWithOther"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("objectId", request.ObjectId),
                new TemplateParam("datasetId", request.DatasetId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            QueryDataError.Response,
            _auth.BearerAuth,
            requestOptions,
            cancellationToken);
}
