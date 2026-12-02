using ActOn.Core;
using ActOn.Core.Authentication;
using ActOn.Core.Authentication.ApiKey;
using ActOn.Core.Authentication.Bearer;

namespace ActOn;

internal sealed class AuthSchemes
{
    public IAuthScheme Sec0 { get; }
    public IAuthScheme BearerAuth { get; }

    public AuthSchemes(ActOnClientOptions options)
    {
        Sec0 =
            ApiKeyHeaderScheme.Create(
                "Sec0",
                "Authorization",
                options.Sec0Provider,
                options.Sec0 ?? EnvironmentVariables.Get("ACT_ON_SEC0"));
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("ACT_ON_BEARER_AUTH"));
    }
}
