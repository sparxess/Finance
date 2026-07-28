using Finance.FinanceService.Domain.Favorite;
using Finance.Shared.Exceptions;
using MediatR;

namespace Finance.FinanceService.Application.Favorites.Commands;

public class RemoveFavoriteCommandHandler(IFavoriteRepository favoriteRepository) 
    : IRequestHandler<RemoveFavoriteCommand>
{
    public async Task Handle(RemoveFavoriteCommand request, CancellationToken cancellationToken)
    {
        var favoriteRemoved = 
            await favoriteRepository.RemoveAsync(request.UserId, request.CurrencyId, cancellationToken);
        if (!favoriteRemoved)
        {
            throw new NotFoundException("Избранная валюта не найдена.");
        }      
    }
}
