using Finance.Shared.Exceptions;
using Finance.UserService.Application.Users.Responses;
using Finance.UserService.Domain.Users;
using MediatR;

namespace Finance.UserService.Application.Users.Commands;

public class RefreshCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IUserRepository userRepository,
    ITokenProvider tokenProvider) : IRequestHandler<RefreshCommand, RefreshResponse>
{
    public async Task<RefreshResponse> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        var oldRefreshToken = 
            await refreshTokenRepository.GetActiveByTokenAsync(request.RefreshToken, cancellationToken);
        if (oldRefreshToken is null)
        {
            throw new UnauthorizedException("Refresh-токен недействителен или истек.");
        }
            
        var user = await userRepository.GetByIdAsync(oldRefreshToken.UserId, cancellationToken);
        if (user is null)
        {
            throw new UnauthorizedException("Пользователь не найден.");
        }
            
        await refreshTokenRepository.RevokeAsync(oldRefreshToken, cancellationToken);

        var (accessToken, expiresAt) = tokenProvider.GenerateAccessToken(user);
        var newRefreshTokenValue = tokenProvider.GenerateRefreshToken();
        var newRefreshToken = RefreshToken.Create(user.Id, newRefreshTokenValue, DateTime.UtcNow.Add(tokenProvider.RefreshTokenLifetime));

        await refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);

        return new RefreshResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = expiresAt,
            RefreshToken = newRefreshTokenValue
        };
    }
}
