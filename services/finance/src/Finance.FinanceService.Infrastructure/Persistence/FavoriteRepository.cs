using Finance.FinanceService.Domain.Favorite;
using Microsoft.EntityFrameworkCore;

namespace Finance.FinanceService.Infrastructure.Persistence;

public class FavoriteRepository(FinanceDbContext dbContext) : IFavoriteRepository
{
    public async Task<IReadOnlyList<int>> GetCurrencyIdsByUserAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var result = await dbContext.Favorites
            .Where(favorite => favorite.UserId == userId)
            .Select(favorite => favorite.CurrencyId)
            .ToListAsync(cancellationToken);

        return result;
    }
        

    public async Task<bool> ExistsAsync(
        int userId,
        int currencyId,
        CancellationToken cancellationToken)
    {
        var result = await dbContext.Favorites
            .AnyAsync(favorite => favorite.UserId == userId && favorite.CurrencyId == currencyId, cancellationToken);

        return result;
    }
        

    public async Task AddAsync(
        Favorite favorite,
        CancellationToken cancellationToken)
    {
        dbContext.Favorites.Add(favorite);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> RemoveAsync(
        int userId,
        int currencyId,
        CancellationToken cancellationToken)
    {
        var favorite = await dbContext.Favorites
            .FirstOrDefaultAsync(favorite => favorite.UserId == userId && favorite.CurrencyId == currencyId, cancellationToken);

        if (favorite is null)
        {
            return false;
        }

        dbContext.Favorites.Remove(favorite);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
