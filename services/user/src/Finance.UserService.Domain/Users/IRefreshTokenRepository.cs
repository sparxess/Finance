namespace Finance.UserService.Domain.Users;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken);

    Task<RefreshToken?> GetActiveAsync(int userId, string token, CancellationToken cancellationToken);

    Task RevokeAsync(RefreshToken refreshToken, CancellationToken cancellationToken);

    Task<RefreshToken?> GetActiveByTokenAsync(string token, CancellationToken cancellationToken);
}
