using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.CalCom.HttpClients.Tests;

internal sealed class EchoHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
        Task.FromResult(new HttpResponseMessage());
}
