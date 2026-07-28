using Finance.FinanceService.Domain.Currencies;
using MediatR;

namespace Finance.FinanceService.Application.Currencies.Queries;

public class GetAllCurrenciesQueryHandler(ICurrencyRepository currencyRepository)
    : IRequestHandler<GetAllCurrenciesQuery, IReadOnlyList<CurrencyRateDto>>
{
    public async Task<IReadOnlyList<CurrencyRateDto>> Handle(
        GetAllCurrenciesQuery request,
        CancellationToken cancellationToken)
    {
        var currencies = await currencyRepository.GetAllCurrenciesAsync(cancellationToken);
        var result = currencies
            .Select(currency => new CurrencyRateDto 
                { 
                    CurrencyId = currency.Id,
                    Name = currency.Name,
                    Rate = currency.Rate 
                })
            .ToList();

        return result;
    }
}
