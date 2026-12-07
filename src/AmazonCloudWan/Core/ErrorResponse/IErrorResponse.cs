using System.Threading;
using System.Threading.Tasks;
using AmazonCloudWan.Core.Models;

namespace AmazonCloudWan.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
