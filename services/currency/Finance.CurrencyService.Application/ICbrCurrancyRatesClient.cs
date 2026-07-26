namespace Finance.CurrencyService.Application;

public interface ICbrCurrancyRatesClient
{
    Task<IReadOnlyList<CbrCurrencyRate>> GetCurrancyRatesAsync(CancellationToken cancellationToken);
}
