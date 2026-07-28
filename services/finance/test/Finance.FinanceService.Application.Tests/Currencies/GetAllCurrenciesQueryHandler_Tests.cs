using Finance.FinanceService.Application.Currencies.Queries;
using Finance.FinanceService.Domain.Currencies;
using NSubstitute;
using Shouldly;

namespace Finance.FinanceService.Application.Tests.Currencies;

public class GetAllCurrenciesQueryHandler_Tests
{
    private readonly ICurrencyRepository _currencyRepository = Substitute.For<ICurrencyRepository>();
    private readonly GetAllCurrenciesQueryHandler _handler;

    public GetAllCurrenciesQueryHandler_Tests()
    {
        _handler = new GetAllCurrenciesQueryHandler(_currencyRepository);
    }

    [Fact]
    public async Task Should_ReturnAllCurrencies_When_Called()
    {
        var currencies = new[]
        {
            new CurrencyRate
            {
                Id = 16,
                Name = "Доллар США",
                Rate = 78.0308m
            },
            new CurrencyRate
            {
                Id = 17,
                Name = "Евро",
                Rate = 88.8927m
            }
        };
        _currencyRepository.GetAllCurrenciesAsync(Arg.Any<CancellationToken>()).Returns(currencies);

        var result = await _handler.Handle(new GetAllCurrenciesQuery(), CancellationToken.None);

        result.Count.ShouldBe(2);
        result[0].Name.ShouldBe("Доллар США");
        result[0].Rate.ShouldBe(78.0308m);
        result[1].Name.ShouldBe("Евро");
        result[1].Rate.ShouldBe(88.8927m);
    }

    [Fact]
    public async Task Should_ReturnEmptyList_When_NoCurrenciesInDatabase()
    {
        _currencyRepository
            .GetAllCurrenciesAsync(Arg.Any<CancellationToken>())
            .Returns(Array.Empty<CurrencyRate>());

        var result = await _handler.Handle(new GetAllCurrenciesQuery(), CancellationToken.None);

        result.ShouldBeEmpty();
    }
}
