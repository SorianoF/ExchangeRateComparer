using ExchangeRateComparer.Interfaces;
using ExchangeRateComparer.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparer.Services
{
    public class ExchangeService
    {
        private readonly IEnumerable<IExchangeRateProvider> _providers;
        private readonly ILogger<ExchangeService> _log;

        public ExchangeService(IEnumerable<IExchangeRateProvider> providers, ILogger<ExchangeService> log)
        {
            _providers = providers;
            _log = log;
        }

        public async Task<ExchangeResult?> GetBestOfferAsync(ExchangeRequest request, TimeSpan overallTimeout)
        {
            using var cts = new CancellationTokenSource(overallTimeout);
            var ct = cts.Token;

            var tasks = _providers.Select(async p =>
            {
                try
                {
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    var r = await p.GetExchangeAsync(request, ct);
                    sw.Stop();
                    if (r != null) _log.LogInformation("Provider {Provider} returned {Converted} in {Ms}ms", p.Name, r.ConvertedAmount, sw.ElapsedMilliseconds);
                    return r;
                }
                catch
                {
                    return null;
                }
            });

            var results = await Task.WhenAll(tasks);
            var valid = results.Where(x => x != null).Cast<ExchangeResult>();
            return valid.OrderByDescending(x => x.ConvertedAmount).FirstOrDefault();
        }
    }
}
