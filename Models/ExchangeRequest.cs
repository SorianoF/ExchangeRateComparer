using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparer.Models
{
    public class ExchangeRequest
    {
        public string SourceCurrency {  get; set; }
        public string TargetCurrency { get; set; }
        public decimal Amount { get; set; }

        public ExchangeRequest(string sourceCurrency, string targetCurrency, decimal amount)
        {
            SourceCurrency = sourceCurrency;
            TargetCurrency = targetCurrency;
            Amount = amount;
        }
    }
}
