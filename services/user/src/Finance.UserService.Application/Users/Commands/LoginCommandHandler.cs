using Finance.Shared.Exceptions;
using Finance.UserService.Application.Users.Responses;
using Finance.UserService.Domain.Users;
using MediatR;

namespace Finance.UserService.Application.Users.Commands;

public class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider,
    IRefreshTokenRepository refreshTokenRepository) : IRequestHandler<LoginCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByNameAsync(request.Name, cancellationToken);
        if (user is null || !passwordHasher.Verify(user.Password, request.Password))
        {
            throw new UnauthorizedException("Некорректное имя пользователя или пароль.");
        }
            
        var (accessToken, expiresAt) = tokenProvider.GenerateAccessToken(user);
        var refreshTokenValue = tokenProvider.GenerateRefreshToken();
        var refreshToken = RefreshToken.Create(user.Id, refreshTokenValue, DateTime.UtcNow.Add(tokenProvider.RefreshTokenLifetime));

        await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

        return new LoginResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = expiresAt,
            RefreshToken = refreshTokenValue
        };
    }
}
