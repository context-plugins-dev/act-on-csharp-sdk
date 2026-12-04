using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ActOn.Core;
using ActOn.Core.ErrorResponse;
using ActOn.Core.Exceptions;
using ActOn.Core.Models;
using ActOn.Core.Request;
using ActOn.Core.Response;
using ActOn.Errors;
using ActOn.Models;
using ActOn.Requests.Logo;

namespace ActOn.Api;

public sealed class Logo
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Logo(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add a logo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Api1LogoResponseWithStatus"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddALogoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a logo image file or URL to your account.
    /// </remarks>
    public Task<Api1LogoResponseWithStatus> AddALogo(AddALogoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/1/logo"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Api1LogoResponseWithStatus>(),
            AddALogoError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a logo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Api1LogoResponseDeleteALogo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteALogoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete the specified logo from your account.
    /// </remarks>
    public Task<Api1LogoResponseDeleteALogo> DeleteALogo(DeleteALogoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/1/logo/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<Api1LogoResponseDeleteALogo>(),
            DeleteALogoError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a logo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Api1LogoResponseGetALogo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetALogoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets the specified logo from your account.
    /// </remarks>
    public Task<Api1LogoResponseGetALogo> GetALogo(GetALogoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/1/logo/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Api1LogoResponseGetALogo>(),
            GetALogoError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get logo list
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Api1LogoResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of the logos in the account.
    /// </remarks>
    public Task<Api1LogoResponse> GetLogoList(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/1/logo"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Api1LogoResponse>(),
            RawErrorResponse.Instance,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a logo
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Api1LogoResponseWithStatus"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateALogoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Updates the information for an existing logo in your logo repository.
    /// </remarks>
    public Task<Api1LogoResponseWithStatus> UpdateALogo(UpdateALogoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/1/logo/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<Api1LogoResponseWithStatus>(),
            UpdateALogoError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);
}
