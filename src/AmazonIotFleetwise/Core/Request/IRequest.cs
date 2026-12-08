using System.Net.Http;

namespace AmazonIotFleetwise.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
