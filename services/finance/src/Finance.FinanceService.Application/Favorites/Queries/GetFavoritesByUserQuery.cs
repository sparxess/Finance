using MediatR;

namespace Finance.FinanceService.Application.Favorites.Queries;

public class GetFavoritesByUserQuery : IRequest<IReadOnlyList<CurrencyRateDto>>
{
    public int UserId { get; set; }
}
