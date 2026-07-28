using Finance.FinanceService.Application.Favorites.Queries;
using Finance.FinanceService.Domain.Currencies;
using Finance.FinanceService.Domain.Favorite;
using MediatR;

namespace Finance.FinanceService.Application.Favorites;

public class GetFavoritesByUserQueryHandler(
    IFavoriteRepository favoriteRepository,
    ICurrencyRepository currencyRepository) 
    : IRequestHandler<GetFavoritesByUserQuery, IReadOnlyList<CurrencyRateDto>>
{
    public async Task<IReadOnlyList<CurrencyRateDto>> Handle(
        GetFavoritesByUserQuery request,
        CancellationToken cancellationToken)
    {
        var favoriteCurrencyIds = 
            await favoriteRepository.GetCurrencyIdsByUserAsync(request.UserId, cancellationToken);
        if (favoriteCurrencyIds.Count == 0)
        {
            return [];
        }
            
        var currencies = await currencyRepository.GetCurrenciesByIdsAsync(favoriteCurrencyIds, cancellationToken);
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
