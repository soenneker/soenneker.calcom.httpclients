using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.Utils.HttpClientCache;

namespace Soenneker.CalCom.HttpClients.Tests;

public sealed class ClientConfigurationTests
{
    [Test]
    public async Task CachedClientAndNewProviderUseIndependentSettings(CancellationToken cancellationToken)
    {
        using var cache = new HttpClientCache();
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["CalCom:ApiKey"] = "sample";

        await using var first = new CalComOpenApiHttpClient(cache, config);
        var original = await first.Get(cancellationToken);
        if (original.BaseAddress != new Uri("https://api.cal.com/v1"))
            throw new InvalidOperationException("Unexpected initial endpoint.");

        config["CalCom:ClientBaseUrl"] = "https://override.invalid/api/";
        if (!ReferenceEquals(original, await first.Get(cancellationToken)))
            throw new InvalidOperationException("The cached client changed.");

        await using var second = new CalComOpenApiHttpClient(cache, config);
        var client = await second.Get(cancellationToken);
        if (ReferenceEquals(original, client) || client.BaseAddress != new Uri("https://override.invalid/api/"))
            throw new InvalidOperationException("New provider did not use the configured endpoint.");
    }
}
