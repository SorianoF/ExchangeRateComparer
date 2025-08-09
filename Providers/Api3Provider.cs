using ExchangeRateComparer.Interfaces;
using ExchangeRateComparer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparer.Providers
{
    public class Api3Provider : IExchangeRateProvider
    {
        private readonly HttpClient _http;
        public string Name => "CurrencyFreaks";

        public Api3Provider(HttpClient http)
        {
            _http = http;
        }

        private record Api3Response(Dictionary<string, decimal> rates);

        public async Task<ExchangeResult?> GetExchangeAsync(ExchangeRequest request, CancellationToken ct)
        {
            try
            {
                // Debes registrar tu API Key gratis en https://currencyfreaks.com
                var url = $"/v2.0/rates/latest?apikey=846d2f2d38ee441e8d99775b7181b4ae&symbols={request.TargetCurrency}&base={request.SourceCurrency}";
                var body = await _http.GetFromJsonAsync<Api3Response>(url, cancellationToken: ct);
                if (body is null || !body.rates.ContainsKey(request.TargetCurrency)) return null;

                var rate = body.rates[request.TargetCurrency];
                var converted = rate * request.Amount;
                return new ExchangeResult(Name, rate, converted);
            }
            catch
            {
                return null;
            }
        }
    }
}
