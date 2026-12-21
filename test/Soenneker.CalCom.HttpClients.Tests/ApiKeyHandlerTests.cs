using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.CalCom.HttpClients.Tests;

public sealed class ApiKeyHandlerTests
{
    [Test]
    [Arguments("", "?apiKey=a%2Bb%20%26")]
    [Arguments("?x=a%2Fb", "?x=a%2Fb&apiKey=a%2Bb%20%26")]
    [Arguments("?x=1#section", "?x=1&apiKey=a%2Bb%20%26#section")]
    [Arguments("?apiKey=existing", "?apiKey=existing")]
    [Arguments("?x=1&apiKey", "?x=1&apiKey")]
    public async Task AppendsKeyOnlyWhenMissing(string suffix, string expected, CancellationToken cancellationToken)
    {
        const string endpoint = "https://example.invalid:8443/v1/events";
        using var invoker = new HttpMessageInvoker(new CalComApiKeyHandler("a+b &") { InnerHandler = new EchoHandler() });
        using var request = new HttpRequestMessage(HttpMethod.Get, endpoint + suffix);
        using var response = await invoker.SendAsync(request, cancellationToken);
        if (request.RequestUri?.AbsoluteUri != endpoint + expected)
            throw new InvalidOperationException("Incorrect request URI.");
    }
}
