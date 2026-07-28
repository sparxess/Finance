using Finance.FinanceService.Application.Favorites;
using Finance.FinanceService.Application.Favorites.Queries;
using Finance.FinanceService.Domain.Currencies;
using Finance.FinanceService.Domain.Favorite;
using NSubstitute;
using Shouldly;

namespace Finance.FinanceService.Application.Tests.Favorites;

public class GetFavoritesByUserQueryHandler_Tests
{
    private readonly IFavoriteRepository _favoriteRepository = Substitute.For<IFavoriteRepository>();
    private readonly ICurrencyRepository _currencyRepository = Substitute.For<ICurrencyRepository>();
    private readonly GetFavoritesByUserQueryHandler _handler;

    private const int TestUserId = 1;

    public GetFavoritesByUserQueryHandler_Tests()
    {
        _handler = new GetFavoritesByUserQueryHandler(_favoriteRepository, _currencyRepository);
    }

    [Fact]
    public async Task Should_ReturnEmptyList_When_UserHasNoFavorites()
    {
        _favoriteRepository.GetCurrencyIdsByUserAsync(TestUserId, Arg.Any<CancellationToken>()).Returns(Array.Empty<int>());

        var query = new GetFavoritesByUserQuery
        {
            UserId = TestUserId
        };
        var result = await _handler.Handle(query, CancellationToken.None);

        result.ShouldBeEmpty();
        await _currencyRepository
            .DidNotReceive()
            .GetCurrenciesByIdsAsync(Arg.Any<IReadOnlyList<int>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ReturnFavorites_When_UserHasFavorites()
    {
        var testFavoriteId = 16;

        var currencyRate = new CurrencyRate
        {
            Id = testFavoriteId,
            Name = "Доллар США",
            Rate = 78.0308m
        };

        _favoriteRepository
            .GetCurrencyIdsByUserAsync(TestUserId, Arg.Any<CancellationToken>())
            .Returns([testFavoriteId]);

        _currencyRepository
            .GetCurrenciesByIdsAsync(Arg.Is<IReadOnlyList<int>>(ids => ids.Contains(testFavoriteId)), Arg.Any<CancellationToken>())
            .Returns([currencyRate]);

        var result = await _handler.Handle(new GetFavoritesByUserQuery { UserId = TestUserId }, CancellationToken.None);

        result.Count.ShouldBe(1);
        result[0].Name.ShouldBe("Доллар США");
        result[0].Rate.ShouldBe(78.0308m);
    }
}
