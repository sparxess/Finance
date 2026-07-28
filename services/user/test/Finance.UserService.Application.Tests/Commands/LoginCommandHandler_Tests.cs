using Finance.Shared.Exceptions;
using Finance.UserService.Application.Users.Commands;
using Finance.UserService.Domain.Users;
using NSubstitute;
using Shouldly;

namespace Finance.UserService.UnitTests.Commands;

public class LoginCommandHandler_Tests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly ITokenProvider _tokenService = Substitute.For<ITokenProvider>();
    private readonly IRefreshTokenRepository _refreshTokenRepository = Substitute.For<IRefreshTokenRepository>();
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandler_Tests()
    {
        _handler = new LoginCommandHandler(_userRepository, _passwordHasher, _tokenService, _refreshTokenRepository);
    }

    [Fact]
    public async Task Should_ReturnTokensAndSaveRefreshToken_When_CredentialsAreValid()
    {
        var user = User.Create("testLogin", "hashedPassword");
        var expiresAt = DateTime.UtcNow.AddMinutes(15);

        _userRepository.GetByNameAsync("testLogin", Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.Verify("hashedPassword", "testPassword").Returns(true);
        _tokenService.GenerateAccessToken(user).Returns(("accessToken", expiresAt));
        _tokenService.GenerateRefreshToken().Returns("refreshToken");
        _tokenService.RefreshTokenLifetime.Returns(TimeSpan.FromDays(90));

        var loginCommand = new LoginCommand
        {
            Name = "testLogin",
            Password = "testPassword"
        };

        var response = await _handler.Handle(loginCommand, CancellationToken.None);

        response.AccessToken.ShouldBe("accessToken");
        response.RefreshToken.ShouldBe("refreshToken");
        await _refreshTokenRepository.Received(1).AddAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ThrowUnauthorizedException_When_UserNotFound()
    {
        _userRepository.GetByNameAsync("testLogin", Arg.Any<CancellationToken>()).Returns((User?)null);
        var loginCommand = new LoginCommand
        {
            Name = "testLogin",
            Password = "testPassword"
        };

        await Should.ThrowAsync<UnauthorizedException>(() =>
            _handler.Handle(loginCommand, CancellationToken.None));

        await _refreshTokenRepository.DidNotReceive().AddAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ThrowUnauthorizedException_When_PasswordIsWrong()
    {
        var user = User.Create("testLogin", "hashedPassword");
        _userRepository.GetByNameAsync("testLogin", Arg.Any<CancellationToken>()).Returns(user);
        _passwordHasher.Verify("hashedPassword", "wrongPassword").Returns(false);

        var loginCommand = new LoginCommand
        {
            Name = "testLogin",
            Password = "wrongPassword"
        };

        await Should.ThrowAsync<UnauthorizedException>(() =>
            _handler.Handle(loginCommand, CancellationToken.None));

        await _refreshTokenRepository.DidNotReceive().AddAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }
}
