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
using ActOn.Models;
using ActOn.Models.AnyOf;
using ActOn.Requests.Ucl;

namespace ActOn.Api;

public sealed class Ucl
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Ucl(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Add a single contact to the Act-On Contacts List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddASingleContactToTheActOnContactsListError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> AddASingleContactToTheActOnContactsList(AddASingleContactToTheActOnContactsListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/"),
            [new TemplateParam("accountId", request.AccountId)],
            [new Param("createContactMethod", request.CreateContactMethod)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AddASingleContactToTheActOnContactsListError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Contacts to a Direct Select Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddContactsToADirectSelectSegmentError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> AddContactsToADirectSelectSegment(AddContactsToADirectSelectSegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/{segmentId}/contacts"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("segmentId", request.SegmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AddContactsToADirectSelectSegmentError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Contacts to a Direct Select Segment By External id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddContactsToADirectSelectSegmentByExternalIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> AddContactsToADirectSelectSegmentByExternalId(AddContactsToADirectSelectSegmentByExternalIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/{segmentId}/externalId/contacts"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("segmentId", request.SegmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            AddContactsToADirectSelectSegmentByExternalIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UclV2SchemaFieldResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AddFieldError"/> when the server returns an error response.</exception>
    public Task<UclV2SchemaFieldResponse> AddField(AddFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/schema/field/"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UclV2SchemaFieldResponse>(),
            AddFieldError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UclV2SegmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateASegmentError"/> when the server returns an error response.</exception>
    public Task<UclV2SegmentResponse> CreateASegment(CreateASegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UclV2SegmentResponse>(),
            CreateASegmentError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an Import Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UclV2ImportDefinitionResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CreateAnImportDefinitionError"/> when the server returns an error response.</exception>
    public Task<UclV2ImportDefinitionResponse> CreateAnImportDefinition(CreateAnImportDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/import/definition"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UclV2ImportDefinitionResponse>(),
            CreateAnImportDefinitionError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete contact in the Act-On Contacts List by email address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactInTheActOnContactsListByEmailAddressError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteContactInTheActOnContactsListByEmailAddress(DeleteContactInTheActOnContactsListByEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/email/{emailAddress}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("emailAddress", request.EmailAddress),
            ],
            [new Param("deleteContactPolicy", request.DeleteContactPolicy)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactInTheActOnContactsListByEmailAddressError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete contact in the Act-On Contacts List by externalId and object type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactInTheActOnContactsListByExternalidAndObjectTypeError"/> when the server returns an error response.</exception>
    public Task<bool> DeleteContactInTheActOnContactsListByExternalidAndObjectType(DeleteContactInTheActOnContactsListByExternalidAndObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/externalId/{objectType}/{externalId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("externalId", request.ExternalId),
                new TemplateParam("objectType", request.ObjectType),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            DeleteContactInTheActOnContactsListByExternalidAndObjectTypeError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete contacts in the Act-On Contacts List by emails
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactsInTheActOnContactsListByEmailsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteContactsInTheActOnContactsListByEmails(DeleteContactsInTheActOnContactsListByEmailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/emails"),
            [new TemplateParam("accountId", request.AccountId)],
            [new Param("deleteContactPolicy", request.DeleteContactPolicy)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactsInTheActOnContactsListByEmailsError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete contacts in the Act-On Contacts List by ids
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContactsInTheActOnContactsListByIdsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteContactsInTheActOnContactsListByIds(DeleteContactsInTheActOnContactsListByIdsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/ids"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteContactsInTheActOnContactsListByIdsError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteFieldError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteField(DeleteFieldRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/schema/field/{fieldId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("fieldId", request.FieldId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteFieldError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Import Definition by Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteImportDefinitionByIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteImportDefinitionById(DeleteImportDefinitionByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/import/definition/{importDefinitionId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("importDefinitionId", request.ImportDefinitionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteImportDefinitionByIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteSegmentError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DeleteSegment(DeleteSegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/{segmentId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("segmentId", request.SegmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DeleteSegmentError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all scores for a contact by email address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAllScoresForAContactByEmailAddressError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetAllScoresForAContactByEmailAddress(GetAllScoresForAContactByEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contactReport/email/{emailAddress}/scores"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("emailAddress", request.EmailAddress),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetAllScoresForAContactByEmailAddressError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all scores for a contact by externalId and object type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAllScoresForAContactByExternalidAndObjectTypeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetAllScoresForAContactByExternalidAndObjectType(GetAllScoresForAContactByExternalidAndObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contactReport/externalId/{objectType}/{externalId}/scores"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("externalId", request.ExternalId),
                new TemplateParam("objectType", request.ObjectType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetAllScoresForAContactByExternalidAndObjectTypeError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all scores for a contact by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAllScoresForAContactByIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetAllScoresForAContactById(GetAllScoresForAContactByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contactReport/id/{id}/scores"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetAllScoresForAContactByIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all segments that the contact belong by email address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAllSegmentsThatTheContactBelongByEmailAddressError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetAllSegmentsThatTheContactBelongByEmailAddress(GetAllSegmentsThatTheContactBelongByEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contactReport/email/{emailAddress}/segments"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("emailAddress", request.EmailAddress),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetAllSegmentsThatTheContactBelongByEmailAddressError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all segments that the contact belong by externalId and object type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetAllSegmentsThatTheContactBelongByExternalidAndObjectType(GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contactReport/externalId/{objectType}/{externalId}/segments"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("externalId", request.ExternalId),
                new TemplateParam("objectType", request.ObjectType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetAllSegmentsThatTheContactBelongByExternalidAndObjectTypeError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all segments that the contact belong by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAllSegmentsThatTheContactBelongByIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetAllSegmentsThatTheContactBelongById(GetAllSegmentsThatTheContactBelongByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contactReport/id/{id}/segments"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetAllSegmentsThatTheContactBelongByIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contact history by email address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactHistoryByEmailAddressError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactHistoryByEmailAddress(GetContactHistoryByEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contactReport/email/{emailAddress}/activity"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("emailAddress", request.EmailAddress),
            ],
            [new Param("monthsOfPastData", request.MonthsOfPastData)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactHistoryByEmailAddressError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contact history by externalId and object type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactHistoryByExternalidAndObjectTypeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactHistoryByExternalidAndObjectType(GetContactHistoryByExternalidAndObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contactReport/externalId/{objectType}/{externalId}/activity"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("externalId", request.ExternalId),
                new TemplateParam("objectType", request.ObjectType),
            ],
            [new Param("monthsOfPastData", request.MonthsOfPastData)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactHistoryByExternalidAndObjectTypeError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contact history by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactHistoryByIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactHistoryById(GetContactHistoryByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contactReport/id/{id}/activity"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("id", request.Id)],
            [new Param("monthsOfPastData", request.MonthsOfPastData)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactHistoryByIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contact in the Act-On Contacts List by cookie id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactInTheActOnContactsListByCookieIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactInTheActOnContactsListByCookieId(GetContactInTheActOnContactsListByCookieIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/cookieId/{cookieId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("cookieId", request.CookieId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactInTheActOnContactsListByCookieIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contact in the Act-On Contacts List by externalId and object type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactInTheActOnContactsListByExternalidAndObjectTypeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactInTheActOnContactsListByExternalidAndObjectType(GetContactInTheActOnContactsListByExternalidAndObjectTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/externalId/{objectType}/{externalId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("externalId", request.ExternalId),
                new TemplateParam("objectType", request.ObjectType),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactInTheActOnContactsListByExternalidAndObjectTypeError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contact in the Act-On Contacts List by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactInTheActOnContactsListByIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactInTheActOnContactsListById(GetContactInTheActOnContactsListByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/id/{id}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactInTheActOnContactsListByIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Contacts from a Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactsFromASegmentError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactsFromASegment(GetContactsFromASegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/{segmentId}/contacts"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("segmentId", request.SegmentId)],
            [new Param("page", request.Page), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactsFromASegmentError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contacts from the Act-On Contacts List
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactsFromTheActOnContactsListError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactsFromTheActOnContactsList(GetContactsFromTheActOnContactsListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("createdAfter", request.CreatedAfter),
                new Param("createdBefore", request.CreatedBefore),
                new Param("page", request.Page),
                new Param("pageSize", request.PageSize),
                new Param("updatedAfter", request.UpdatedAfter),
                new Param("updatedBefore", request.UpdatedBefore),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactsFromTheActOnContactsListError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contacts from the Act-On Contacts List by email address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactsFromTheActOnContactsListByEmailAddressError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactsFromTheActOnContactsListByEmailAddress(GetContactsFromTheActOnContactsListByEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/email/{emailAddress}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("emailAddress", request.EmailAddress),
            ],
            [new Param("page", request.Page), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactsFromTheActOnContactsListByEmailAddressError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contacts from the Act-On Contacts List specifying the fields to be returned
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturned(GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/byFields"),
            [new TemplateParam("accountId", request.AccountId)],
            [
                new Param("createdAfter", request.CreatedAfter),
                new Param("createdBefore", request.CreatedBefore),
                new Param("page", request.Page),
                new Param("pageSize", request.PageSize),
                new Param("updatedAfter", request.UpdatedAfter),
                new Param("updatedBefore", request.UpdatedBefore),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetContactsFromTheActOnContactsListSpecifyingTheFieldsToBeReturnedError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Import Definition by Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetImportDefinitionByIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetImportDefinitionById(GetImportDefinitionByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/import/definition/{importDefinitionId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("importDefinitionId", request.ImportDefinitionId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetImportDefinitionByIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Import Definitions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetImportDefinitionsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetImportDefinitions(GetImportDefinitionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/import/definition"),
            [new TemplateParam("accountId", request.AccountId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetImportDefinitionsError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Import status
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UclV2ImportStatusResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetImportStatusError"/> when the server returns an error response.</exception>
    public Task<UclV2ImportStatusResponse> GetImportStatus(GetImportStatusRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/import/status/{importId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("importId", request.ImportId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<UclV2ImportStatusResponse>(),
            GetImportStatusError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Schema
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSchemaApiError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetSchema(GetSchemaOperationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/schema/"),
            [new TemplateParam("accountId", request.AccountId)],
            [new Param("skipHidden", request.SkipHidden), new Param("skipReadOnly", request.SkipReadOnly)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetSchemaApiError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Segment by Id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegmentByIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetSegmentById(GetSegmentByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/{segmentId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("segmentId", request.SegmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetSegmentByIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Segments
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegmentsError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetSegments(GetSegmentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/"),
            [new TemplateParam("accountId", request.AccountId)],
            [new Param("page", request.Page), new Param("pageSize", request.PageSize)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GetSegmentsError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Import Contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UclV2ImportContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ImportContactsError"/> when the server returns an error response.</exception>
    public Task<UclV2ImportContactsResponse> ImportContacts(ImportContactsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/import/contacts/{importDefinitionId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("importDefinitionId", request.ImportDefinitionId),
            ],
            [new Param("cleanupImportDefinition", request.CleanupImportDefinition)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<UclV2ImportContactsResponse>(),
            ImportContactsError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Contacts from Direct Select Segment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveContactsFromDirectSelectSegmentError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> RemoveContactsFromDirectSelectSegment(RemoveContactsFromDirectSelectSegmentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/{segmentId}/contacts"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("segmentId", request.SegmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemoveContactsFromDirectSelectSegmentError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Contacts from Direct Select Segment by email
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveContactsFromDirectSelectSegmentByEmailError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> RemoveContactsFromDirectSelectSegmentByEmail(RemoveContactsFromDirectSelectSegmentByEmailRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/{segmentId}/email/contact"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("segmentId", request.SegmentId)],
            [new Param("email", request.Email), new Param("policy", request.Policy)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemoveContactsFromDirectSelectSegmentByEmailError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Remove Contacts from Direct Select Segment by external id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RemoveContactsFromDirectSelectSegmentByExternalIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> RemoveContactsFromDirectSelectSegmentByExternalId(RemoveContactsFromDirectSelectSegmentByExternalIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/{segmentId}/externalId/contacts"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("segmentId", request.SegmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RemoveContactsFromDirectSelectSegmentByExternalIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Import Contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="UclV2UclV2ImportContactsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TestApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create one or more users for an account. Each user is sent as an element in a JSON array.
    /// </remarks>
    public Task<UclV2UclV2ImportContactsResponse> TestApi(TestApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/ucl/v2/{accountId}/import/contacts/{importDefinitionId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("importDefinitionId", request.ImportDefinitionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("RAW_BODY", request.RawBody), new Param("filter", request.Filter)),
            JsonResponse.Create<UclV2UclV2ImportContactsResponse>(),
            TestApiError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an Import Definition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateAnImportDefinitionError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateAnImportDefinition(UpdateAnImportDefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/import/definition/{importDefinitionId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("importDefinitionId", request.ImportDefinitionId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateAnImportDefinitionError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update contact in the Act-On Contacts list by externalId &amp; objectType, fallback…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatch(UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/externalId/{objectType}/{externalId}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("externalId", request.ExternalId),
                new TemplateParam("objectType", request.ObjectType),
            ],
            [new Param("upsertContactPolicy", request.UpsertContactPolicy)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateContactInTheActOnContactsListByExternalidObjecttypeFallbackToEmailMatchError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update contact in the Act-On Contacts List by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateContactInTheActOnContactsListByIdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateContactInTheActOnContactsListById(UpdateContactInTheActOnContactsListByIdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/id/{id}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateContactInTheActOnContactsListByIdError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update contacts in the Act-On Contacts List by email address
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateContactsInTheActOnContactsListByEmailAddressError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateContactsInTheActOnContactsListByEmailAddress(UpdateContactsInTheActOnContactsListByEmailAddressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/contact/email/{emailAddress}"),
            [
                new TemplateParam("accountId", request.AccountId),
                new TemplateParam("emailAddress", request.EmailAddress),
            ],
            [new Param("upsertContactPolicy", request.UpsertContactPolicy)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateContactsInTheActOnContactsListByEmailAddressError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update FieldDefinition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateFielddefinitionError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateFielddefinition(UpdateFielddefinitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/schema/field/{fieldId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("fieldId", request.FieldId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateFielddefinitionError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update Segment. If it's a Direct Select Segment, only the name can be updated
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdated(UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/ucl/v2/{accountId}/segment/{segmentId}"),
            [new TemplateParam("accountId", request.AccountId), new TemplateParam("segmentId", request.SegmentId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UpdateSegmentIfItsADirectSelectSegmentOnlyTheNameCanBeUpdatedError.Response,
            _auth.Sec0,
            requestOptions,
            cancellationToken);
}
