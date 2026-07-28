namespace Finance.FinanceService.Domain.Currencies;

public interface ICurrencyRepository
{
    Task<CurrencyRate?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<IReadOnlyList<CurrencyRate>> GetAllCurrenciesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<CurrencyRate>> GetCurrenciesByIdsAsync(
        IReadOnlyList<int> ids,
        CancellationToken cancellationToken);
}
