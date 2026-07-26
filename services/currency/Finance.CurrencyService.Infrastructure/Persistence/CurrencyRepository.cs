using Finance.CurrencyService.Application;
using Microsoft.EntityFrameworkCore;

namespace Finance.CurrencyService.Infrastructure.Persistence;

public class CurrencyRepository(CurrencyDbContext dbContext) : ICurrencyRepository
{
    public async Task UpsertAsync(IReadOnlyList<CbrCurrencyRate> currencyRates, CancellationToken cancellationToken)
    {
        var existingCurrencyByName = await dbContext.Currencies
            .ToDictionaryAsync(currency => currency.Name, cancellationToken);

        foreach (var currencyRate in currencyRates)
        {
            if (existingCurrencyByName.TryGetValue(currencyRate.Name, out var entity))
            {
                entity.Rate = currencyRate.Rate;
            }
            else
            {
                dbContext.Currencies.Add(new CurrencyEntity
                {
                    Name = currencyRate.Name,
                    Rate = currencyRate.Rate
                });
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
