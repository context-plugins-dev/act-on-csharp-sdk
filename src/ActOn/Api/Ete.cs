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
using ActOn.Models;
using ActOn.Requests.Ete;

namespace ActOn.Api;

public sealed class Ete
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ete(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// ETE Request
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EteV1EmailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EteRequestError"/> when the server returns an error response.</exception>
    public Task<EteV1EmailResponse> EteRequest(EteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ete/v1/email/{accountid}/{templateid}"),
            [new TemplateParam("accountid", request.Accountid), new TemplateParam("templateid", request.Templateid)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<EteV1EmailResponse>(),
            EteRequestError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);
}
