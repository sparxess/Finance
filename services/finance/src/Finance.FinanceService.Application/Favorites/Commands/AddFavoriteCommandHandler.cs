using Finance.FinanceService.Domain.Currencies;
using Finance.FinanceService.Domain.Favorite;
using Finance.Shared.Exceptions;
using MediatR;

namespace Finance.FinanceService.Application.Favorites.Commands;

public class AddFavoriteCommandHandler(
    IFavoriteRepository favoriteRepository,
    ICurrencyRepository currencyRepository) : IRequestHandler<AddFavoriteCommand>
{
    public async Task Handle(AddFavoriteCommand request, CancellationToken cancellationToken)
    {
        var currency = await currencyRepository.GetByIdAsync(request.CurrencyId, cancellationToken);
        if (currency is null)
        {
            throw new NotFoundException($"Валюта с id: {request.CurrencyId} не найдена.");
        }
            
        if (await favoriteRepository.ExistsAsync(request.UserId, request.CurrencyId, cancellationToken))
        {
            throw new ConflictException("Валюта уже есть в избранных.");
        }

        var favorite = Favorite.Create(request.UserId, request.CurrencyId);
        await favoriteRepository.AddAsync(favorite, cancellationToken);
    }
}
