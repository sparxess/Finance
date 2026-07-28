namespace Finance.FinanceService.Domain.Favorite;

public interface IFavoriteRepository
{
    Task<IReadOnlyList<int>> GetCurrencyIdsByUserAsync(int userId, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int userId, int currencyId, CancellationToken cancellationToken);

    Task AddAsync(Favorite favorite, CancellationToken cancellationToken);

    Task<bool> RemoveAsync(int userId, int currencyId, CancellationToken cancellationToken);
}
