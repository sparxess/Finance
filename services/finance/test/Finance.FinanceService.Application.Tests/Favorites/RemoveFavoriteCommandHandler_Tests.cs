using Finance.FinanceService.Application.Favorites.Commands;
using Finance.FinanceService.Domain.Favorite;
using Finance.Shared.Exceptions;
using NSubstitute;
using Shouldly;

namespace Finance.FinanceService.Application.Tests.Favorites;

public class RemoveFavoriteCommandHandler_Tests
{
    private readonly IFavoriteRepository _favoriteRepository = Substitute.For<IFavoriteRepository>();
    private readonly RemoveFavoriteCommandHandler _handler;

    private const int TestUserId = 1;
    private const int TestFavoriteId = 16;

    public RemoveFavoriteCommandHandler_Tests()
    {
        _handler = new RemoveFavoriteCommandHandler(_favoriteRepository);
    }

    [Fact]
    public async Task Should_RemoveFavorite_When_FavoriteExists()
    {
        _favoriteRepository
            .RemoveAsync(TestUserId, TestFavoriteId, Arg.Any<CancellationToken>())
            .Returns(true);

        var command = new RemoveFavoriteCommand
        {
            UserId = TestUserId,
            CurrencyId = TestFavoriteId
        };

        await _handler.Handle(command, CancellationToken.None);

        await _favoriteRepository
            .Received(1)
            .RemoveAsync(TestUserId, TestFavoriteId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ThrowNotFoundException_When_FavoriteNotFound()
    {
        _favoriteRepository
            .RemoveAsync(TestUserId, TestFavoriteId, Arg.Any<CancellationToken>())
            .Returns(false);

        var command = new RemoveFavoriteCommand
        {
            UserId = TestUserId,
            CurrencyId = TestFavoriteId
        };

        await Should.ThrowAsync<NotFoundException>(() =>
            _handler.Handle(command, CancellationToken.None));
    }
}
