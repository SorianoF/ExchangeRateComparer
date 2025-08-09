using ExchangeRateComparer.Interfaces;
using ExchangeRateComparer.Models;
using ExchangeRateComparer.Providers;
using ExchangeRateComparer.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((ctx, services) =>
    {
        services.AddHttpClient<Api1Provider>(c => c.BaseAddress = new Uri("https://api.exchangerate.host"));
        services.AddHttpClient<Api2Provider>(c => c.BaseAddress = new Uri("https://api.frankfurter.app"));
        services.AddHttpClient<Api3Provider>(c => c.BaseAddress = new Uri("https://api.currencyfreaks.com"));

        services.AddTransient<IExchangeRateProvider, Api1Provider>(sp => sp.GetRequiredService<Api1Provider>());
        services.AddTransient<IExchangeRateProvider, Api2Provider>(sp => sp.GetRequiredService<Api2Provider>());
        services.AddTransient<IExchangeRateProvider, Api3Provider>(sp => sp.GetRequiredService<Api3Provider>());

        services.AddTransient<ExchangeService>();
    })
    .Build();

using var scope = host.Services.CreateScope();
var svc = scope.ServiceProvider.GetRequiredService<ExchangeService>();

var request = new ExchangeRequest("USD", "EUR", 1000m);
var best = await svc.GetBestOfferAsync(request, TimeSpan.FromSeconds(5));

if (best is not null)
    Console.WriteLine($"Best provider: {best.ProviderName} -> {best.ConvertedAmount} (rate {best.Rate})");
else
    Console.WriteLine("No valid offers returned.");

await host.RunAsync();