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
    public class Api1Provider : IExchangeRateProvider
    {
        private readonly HttpClient _http;
        public string Name => "ExchangeRateHost";

        public Api1Provider(HttpClient http)
        {
            _http = http;
        }

        private record Api1Response(bool success, decimal result);

        public async Task<ExchangeResult?> GetExchangeAsync(ExchangeRequest request, CancellationToken ct)
        {
            try
            {
                var url = $"/convert?from={request.SourceCurrency}&to={request.TargetCurrency}&amount={request.Amount}";
                var body = await _http.GetFromJsonAsync<Api1Response>(url, cancellationToken: ct);
                if (body is null || !body.success) return null;

                var rate = body.result / request.Amount;
                return new ExchangeResult(Name, rate, body.result);
            }
            catch
            {
                return null;
            }
        }
    }
}
