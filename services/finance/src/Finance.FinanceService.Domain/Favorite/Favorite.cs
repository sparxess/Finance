namespace Finance.FinanceService.Domain.Favorite;

public class Favorite
{
    public int UserId { get; private set; }
    public int CurrencyId { get; private set; }

    private Favorite(int userId, int currencyId)
    {
        UserId = userId;
        CurrencyId = currencyId;
    }

    public static Favorite Create(int userId, int currencyId) => new(userId, currencyId);
}
