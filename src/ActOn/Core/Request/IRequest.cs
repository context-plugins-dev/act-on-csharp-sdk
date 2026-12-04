using System.Net.Http;

namespace ActOn.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
