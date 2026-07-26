namespace Finance.CurrencyService.Application;

public interface ICurrencyRepository
{
    Task UpsertAsync(IReadOnlyList<CbrCurrencyRate> rates, CancellationToken cancellationToken);
}
