using System.Net.Http;
using ActOn.Api;
using ActOn.Core;
using ActOn.Core.Configuration;
using ActOn.Core.Logging;
using ActOn.Core.Models;

namespace ActOn;

/// <summary>
/// API to manage and import custom objects
/// </summary>
public sealed class ActOnClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public ActOnClient(HttpClient httpClient, ActOnClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "ActOnClient/2.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("ACT_ON_LOG"),
            "ActOnClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Account Account => field ??= new Account(_rawClient, _server, _auth);

    public Campaigns Campaigns => field ??= new Campaigns(_rawClient, _server, _auth);

    /// <summary>
    /// Custom Data Dataset API
    /// </summary>
    public CustomDataDatasetApi CustomDataDatasetApi => field ??= new CustomDataDatasetApi(_rawClient, _server, _auth);

    /// <summary>
    /// Custom Data Query API
    /// </summary>
    public CustomDataQueryApi CustomDataQueryApi => field ??= new CustomDataQueryApi(_rawClient, _server, _auth);

    /// <summary>
    /// Custom Data Schema API
    /// </summary>
    public CustomDataSchemaApi CustomDataSchemaApi => field ??= new CustomDataSchemaApi(_rawClient, _server, _auth);

    public CustomEvents CustomEvents => field ??= new CustomEvents(_rawClient, _server, _auth);

    public Ete Ete => field ??= new Ete(_rawClient, _server, _auth);

    public Footer Footer => field ??= new Footer(_rawClient, _server, _auth);

    public Form Form => field ??= new Form(_rawClient, _server, _auth);

    public Header Header => field ??= new Header(_rawClient, _server, _auth);

    public Image Image => field ??= new Image(_rawClient, _server, _auth);

    public ListApi ListApi => field ??= new ListApi(_rawClient, _server, _auth);

    public Logo Logo => field ??= new Logo(_rawClient, _server, _auth);

    public Media Media => field ??= new Media(_rawClient, _server, _auth);

    public Medialink Medialink => field ??= new Medialink(_rawClient, _server, _auth);

    public Message Message => field ??= new Message(_rawClient, _server, _auth);

    public Page Page => field ??= new Page(_rawClient, _server, _auth);

    public Program Program => field ??= new Program(_rawClient, _server, _auth);

    public Seokeywords Seokeywords => field ??= new Seokeywords(_rawClient, _server, _auth);

    public Seoreport Seoreport => field ??= new Seoreport(_rawClient, _server, _auth);

    public Subscription Subscription => field ??= new Subscription(_rawClient, _server, _auth);

    public Token Token => field ??= new Token(_rawClient, _server, _auth);

    public Ucl Ucl => field ??= new Ucl(_rawClient, _server, _auth);

    public User User => field ??= new User(_rawClient, _server, _auth);
}
