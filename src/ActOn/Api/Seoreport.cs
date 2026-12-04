using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ActOn.Core;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Exceptions;
using ActOn.Core.Models;
using ActOn.Core.Request;
using ActOn.Core.Response;
using ActOn.Requests.Seoreport;

namespace ActOn.Api;

public sealed class Seoreport
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Seoreport(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get a new SEO report
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Run an SEO report on a website that you specify.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetANewSeoReport(GetANewSeoReportRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/1/seoreport"),
            [],
            [new Param("keyword", request.Keyword), new Param("url", request.Url)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            _auth.Sec0,
            requestOptions,
            cancellationToken);
}
