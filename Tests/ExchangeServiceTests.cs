using ExchangeRateComparer.Interfaces;
using ExchangeRateComparer.Models;
using ExchangeRateComparer.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ExchangeRateComparer.Tests
{
    public class ExchangeServiceTests
    {
        [Fact] 
        public async Task SelectsProviderWithHighestConvertedAmount_IgnoresNulls()
        {
            var mock1 = new Mock<IExchangeRateProvider>();
            mock1.SetupGet(m => m.Name).Returns("P1");
            mock1.Setup(m => m.GetExchangeAsync(It.IsAny<ExchangeRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ExchangeResult("P1", 0.9m, 900m));

            var mock2 = new Mock<IExchangeRateProvider>();
            mock2.SetupGet(m => m.Name).Returns("P2");
            mock2.Setup(m => m.GetExchangeAsync(It.IsAny<ExchangeRequest>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync((ExchangeResult?)null);

            var mock3 = new Mock<IExchangeRateProvider>();
            mock3.SetupGet(m => m.Name).Returns("P3");
            mock3.Setup(m => m.GetExchangeAsync(It.IsAny<ExchangeRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ExchangeResult("P3", 091m, 910m));

            var providers = new IExchangeRateProvider[] { mock1.Object, mock2.Object, mock3.Object };
            var svc = new ExchangeService(providers, NullLogger<ExchangeService>.Instance);

            var best = await svc.GetBestOfferAsync(new ExchangeRequest("USD", "EUR", 1000m), TimeSpan.FromSeconds(2));

            Assert.NotNull(best);
            Assert.Equal("P3", best.ProviderName);
        }

        [Fact]
        public async Task ReturnsNullIfAllProvidersFail()
        {
            var mock1 = new Mock<IExchangeRateProvider>();
            mock1.Setup(m => m.GetExchangeAsync(It.IsAny<ExchangeRequest>(), It.IsAny<CancellationToken>()))
                 .ReturnsAsync((ExchangeResult?)null);

            var providers = new IExchangeRateProvider[] { mock1.Object };
            var svc = new ExchangeService(providers, NullLogger<ExchangeService>.Instance);

            var best = await svc.GetBestOfferAsync(new ExchangeRequest("USD", "EUR", 1000m), TimeSpan.FromSeconds(1));
            Assert.Null(best);
        }
    }
}
