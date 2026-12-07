using System.Net.Http;

namespace AmazonCloudWan.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
