using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeRateComparer.Models
{
    public class ExchangeResult
    {
        public string ProviderName { get; set; } 
        public decimal Rate { get; set; }
        public decimal ConvertedAmount { get; set; }

        public ExchangeResult(string providerName, decimal rate, decimal convertedAmount)
        {
            ProviderName = providerName;
            Rate = rate;
            ConvertedAmount = convertedAmount; 
        }
    }
}
