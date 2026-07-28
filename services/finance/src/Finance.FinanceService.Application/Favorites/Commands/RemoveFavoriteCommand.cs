using MediatR;

namespace Finance.FinanceService.Application.Favorites.Commands;

public class RemoveFavoriteCommand : IRequest
{
    public int UserId { get; set; }
    public int CurrencyId { get; set; }
}
