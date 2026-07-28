using Finance.FinanceService.Domain.Currencies;
using Microsoft.EntityFrameworkCore;

namespace Finance.FinanceService.Infrastructure.Persistence;

public class CurrencyRepository(FinanceDbContext dbContext) : ICurrencyRepository
{
    public async Task<CurrencyRate?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await dbContext.Currencies
            .FirstOrDefaultAsync(currencyRate => currencyRate.Id == id, cancellationToken);
        return result;
    }

    public async Task<IReadOnlyList<CurrencyRate>> GetAllCurrenciesAsync(CancellationToken cancellationToken)
    {
        var result = await dbContext.Currencies
            .OrderBy(currencyRate => currencyRate.Name)
            .ToListAsync(cancellationToken);
        return result;
    }    

    public async Task<IReadOnlyList<CurrencyRate>> GetCurrenciesByIdsAsync(
        IReadOnlyList<int> ids,
        CancellationToken cancellationToken)
    {
        var result  = await dbContext.Currencies
            .Where(currencyRate => ids.Contains(currencyRate.Id))
            .ToListAsync(cancellationToken);
        return result;
    }    
}
