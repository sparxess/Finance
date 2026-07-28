using MediatR;

namespace Finance.FinanceService.Application.Favorites.Commands;

public class AddFavoriteCommand : IRequest
{
    public int UserId { get; set; }
    public int CurrencyId { get; set; }
}
