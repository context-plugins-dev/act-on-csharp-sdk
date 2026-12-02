using System.Threading;
using System.Threading.Tasks;
using ActOn.Core.Models;

namespace ActOn.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
