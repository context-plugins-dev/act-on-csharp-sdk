using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ActOn.Core;
using ActOn.Core.Authentication;
using ActOn.Core.Exceptions;
using ActOn.Core.Models;
using ActOn.Core.Request;
using ActOn.Core.Response;
using ActOn.Errors;
using ActOn.Models;
using ActOn.Requests.Token;

namespace ActOn.Api;

public sealed class Token
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Token(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Grant-Type Password
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TokenGrantTypePasswordResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GrantTypePasswordError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Use Username and password to get access token and refresh token
    /// </remarks>
    public Task<TokenGrantTypePasswordResponse> GrantTypePassword(GrantTypePasswordRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/token?grant_type=password"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("username", request.Username),
                new Param("password", request.Password),
                new Param("client_id", request.ClientId),
                new Param("client_secret", request.ClientSecret)),
            JsonResponse.Create<TokenGrantTypePasswordResponse>(),
            GrantTypePasswordError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Grant-Type Password (Scott)
    /// </summary>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="object"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GrantTypePasswordScottError"/> when the server returns an error response.</exception>
    public Task<object> GrantTypePasswordScott(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<object>(),
            GrantTypePasswordScottError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);
}
