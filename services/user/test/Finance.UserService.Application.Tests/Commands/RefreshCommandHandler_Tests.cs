using Finance.Shared.Exceptions;
using Finance.UserService.Application.Users.Commands;
using Finance.UserService.Domain.Users;
using NSubstitute;
using Shouldly;

namespace Finance.UserService.Application.Tests.Commands;

public class RefreshCommandHandler_Tests
{
    private readonly IRefreshTokenRepository _refreshTokenRepository = Substitute.For<IRefreshTokenRepository>();
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly ITokenProvider _tokenService = Substitute.For<ITokenProvider>();
    private readonly RefreshCommandHandler _handler;

    public RefreshCommandHandler_Tests()
    {
        _handler = new RefreshCommandHandler(_refreshTokenRepository, _userRepository, _tokenService);
    }

    [Fact]
    public async Task Should_ReturnNewTokensAndRotateRefreshToken_When_RefreshTokenIsValid()
    {
        var user = User.Create("testLogin", "hashedPassword");
        var refreshToken = RefreshToken.Create(1, "validRefreshToken", DateTime.UtcNow.AddDays(90));
        var expiresAt = DateTime.UtcNow.AddMinutes(15);

        _refreshTokenRepository
            .GetActiveByTokenAsync("validRefreshToken", Arg.Any<CancellationToken>())
            .Returns(refreshToken);
        _userRepository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(user);
        _tokenService.GenerateAccessToken(user).Returns(("newAccessToken", expiresAt));
        _tokenService.GenerateRefreshToken().Returns("newRefreshToken");
        _tokenService.RefreshTokenLifetime.Returns(TimeSpan.FromDays(90));

        var command = new RefreshCommand
        {
            RefreshToken = "validRefreshToken"
        };

        var response = await _handler.Handle(command, CancellationToken.None);

        response.AccessToken.ShouldBe("newAccessToken");
        response.RefreshToken.ShouldBe("newRefreshToken");
        await _refreshTokenRepository.Received(1).RevokeAsync(refreshToken, Arg.Any<CancellationToken>());
        await _refreshTokenRepository.Received(1).AddAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ThrowUnauthorizedException_When_RefreshTokenIsInvalidOrExpired()
    {
        _refreshTokenRepository
            .GetActiveByTokenAsync("badRefreshToken", Arg.Any<CancellationToken>())
            .Returns((RefreshToken?)null);

        var command = new RefreshCommand 
        { 
            RefreshToken = "badRefreshToken"
        };

        await Should.ThrowAsync<UnauthorizedException>(() =>
            _handler.Handle(command, CancellationToken.None));

        await _userRepository.DidNotReceive().GetByIdAsync(Arg.Any<int>(), Arg.Any<CancellationToken>());
    }
}
