using ExchangeRateComparer.Interfaces;
using ExchangeRateComparer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ExchangeRateComparer.Providers
{
    public class Api2Provider : IExchangeRateProvider
    {
        private readonly HttpClient _http;
        public string Name => "FrankfurterApp";

        public Api2Provider(HttpClient http)
        {
            _http = http;
        }

        private record Api2Response(decimal amount, string @base, string date, Dictionary<string, decimal> rates);

        public async Task<ExchangeResult?> GetExchangeAsync(ExchangeRequest request, CancellationToken ct)
        {
            try
            {
                var url = $"/latest?from={request.SourceCurrency}&to={request.TargetCurrency}";
                var body = await _http.GetFromJsonAsync<Api2Response>(url, cancellationToken: ct);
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
