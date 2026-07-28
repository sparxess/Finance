using MediatR;

namespace Finance.FinanceService.Application.Currencies.Queries;

public class GetAllCurrenciesQuery : IRequest<IReadOnlyList<CurrencyRateDto>>
{
}
