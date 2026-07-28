using Finance.Shared.Exceptions;
using Finance.UserService.Application.Users.Commands;
using Finance.UserService.Domain.Users;
using NSubstitute;
using Shouldly;

namespace Finance.UserService.UnitTests.Commands;

public class LogoutCommandHandler_Tests
{
    private readonly IRefreshTokenRepository _refreshTokenRepository = Substitute.For<IRefreshTokenRepository>();
    private readonly LogoutCommandHandler _handler;

    public LogoutCommandHandler_Tests()
    {
        _handler = new LogoutCommandHandler(_refreshTokenRepository);
    }

    [Fact]
    public async Task Should_RevokeRefreshToken_When_TokenIsActive()
    {
        var refreshToken = RefreshToken.Create(1, "tokenValue", DateTime.UtcNow.AddDays(90));
        _refreshTokenRepository.GetActiveAsync(1, "tokenValue", Arg.Any<CancellationToken>()).Returns(refreshToken);

        var logoutCommand = new LogoutCommand
        {
            UserId = 1,
            RefreshToken = "tokenValue"
        };

        await _handler.Handle(logoutCommand, CancellationToken.None);

        await _refreshTokenRepository.Received(1).RevokeAsync(refreshToken, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ThrowNotFoundException_When_TokenIsUnknownOrRevoked()
    {
        _refreshTokenRepository.GetActiveAsync(1, "badToken", Arg.Any<CancellationToken>()).Returns((RefreshToken?)null);

        var logoutCommand = new LogoutCommand
        {
            UserId = 1,
            RefreshToken = "badToken"
        };

        await Should.ThrowAsync<NotFoundException>(() =>
            _handler.Handle(logoutCommand, CancellationToken.None));

        await _refreshTokenRepository.DidNotReceive().RevokeAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }
}
