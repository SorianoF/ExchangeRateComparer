using ExchangeRateComparer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparer.Interfaces
{
    public interface IExchangeRateProvider
    {
        Task<ExchangeResult?> GetExchangeAsync(ExchangeRequest request, CancellationToken ct);
        string Name { get; } 
    }
}
