using Finance.FinanceService.Application.Favorites.Commands;
using Finance.FinanceService.Domain.Currencies;
using Finance.FinanceService.Domain.Favorite;
using Finance.Shared.Exceptions;
using NSubstitute;
using Shouldly;

namespace Finance.FinanceService.Application.Tests.Favorites;

public class AddFavoriteCommandHandler_Tests
{
    private readonly IFavoriteRepository _favoriteRepository = Substitute.For<IFavoriteRepository>();
    private readonly ICurrencyRepository _currencyRepository = Substitute.For<ICurrencyRepository>();
    private readonly AddFavoriteCommandHandler _handler;

    private const int TestUserId = 1;
    private const int TestFavoriteId = 16;

    public AddFavoriteCommandHandler_Tests()
    {
        _handler = new AddFavoriteCommandHandler(_favoriteRepository, _currencyRepository);
    }

    [Fact]
    public async Task Should_AddFavorite_When_CurrencyExistsAndNotYetFavorited()
    {
        var currencyRate = new CurrencyRate
        {
            Id = TestFavoriteId,
            Name = "Доллар США",
            Rate = 78.0308m
        };

        _currencyRepository
            .GetByIdAsync(TestFavoriteId, Arg.Any<CancellationToken>())
            .Returns(currencyRate);
        
        _favoriteRepository
            .ExistsAsync(TestUserId, TestFavoriteId, Arg.Any<CancellationToken>())
            .Returns(false);

        var command = new AddFavoriteCommand
        {
            UserId = TestUserId,
            CurrencyId = TestFavoriteId
        };

        await _handler.Handle(command, CancellationToken.None);

        await _favoriteRepository.Received(1).AddAsync(
            Arg.Is<Favorite>(favorite => favorite!.UserId == TestUserId && favorite.CurrencyId == TestFavoriteId),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ThrowNotFoundException_When_CurrencyNotFound()
    {
        _currencyRepository
            .GetByIdAsync(TestFavoriteId, Arg.Any<CancellationToken>())
            .Returns((CurrencyRate?)null);

        var command = new AddFavoriteCommand
        {
            UserId = TestUserId,
            CurrencyId = TestFavoriteId
        };

        await Should.ThrowAsync<NotFoundException>(() =>
            _handler.Handle(command, CancellationToken.None));

        await _favoriteRepository
            .DidNotReceive()
            .AddAsync(Arg.Any<Favorite>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ThrowConflictException_When_CurrencyAlreadyFavorited()
    {
        var currencyRate = new CurrencyRate
        {
            Id = TestFavoriteId,
            Name = "Доллар США",
            Rate = 78.0308m
        };

        _currencyRepository
            .GetByIdAsync(TestFavoriteId, Arg.Any<CancellationToken>())
            .Returns(currencyRate);
        
        _favoriteRepository
            .ExistsAsync(TestUserId, TestFavoriteId, Arg.Any<CancellationToken>())
            .Returns(true);

        var command = new AddFavoriteCommand
        {
            UserId = TestUserId,
            CurrencyId = TestFavoriteId
        };

        await Should.ThrowAsync<ConflictException>(() =>
            _handler.Handle(command, CancellationToken.None));

        await _favoriteRepository
            .DidNotReceive()
            .AddAsync(Arg.Any<Favorite>(), Arg.Any<CancellationToken>());
    }
}
