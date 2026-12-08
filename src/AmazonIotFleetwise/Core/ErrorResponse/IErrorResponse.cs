using System.Threading;
using System.Threading.Tasks;
using AmazonIotFleetwise.Core.Models;

namespace AmazonIotFleetwise.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
