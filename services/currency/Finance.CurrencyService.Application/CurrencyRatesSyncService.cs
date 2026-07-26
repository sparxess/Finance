using Microsoft.Extensions.Logging;

namespace Finance.CurrencyService.Application;

public class CurrencyRatesSyncService(
    ICbrCurrancyRatesClient cbrClient,
    ICurrencyRepository currencyRepository,
    ILogger<CurrencyRatesSyncService> logger)
{
    public async Task SyncAsync(CancellationToken cancellationToken)
    {
        var rates = await cbrClient.GetCurrancyRatesAsync(cancellationToken);
        if (rates.Count == 0)
        {
            logger.LogWarning("ЦБ РФ не вернул курсы валют.");
            return;
        }

        await currencyRepository.UpsertAsync(rates, cancellationToken);

        logger.LogInformation("Синхронизировано {Count} курсов валют от ЦБ РФ.", rates.Count);
    }
}
