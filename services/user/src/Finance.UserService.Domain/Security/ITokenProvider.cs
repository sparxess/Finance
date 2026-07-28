namespace Finance.UserService.Domain.Users;

public interface ITokenProvider
{
    TimeSpan RefreshTokenLifetime { get; }

    (string AccessToken, DateTime ExpiresAt) GenerateAccessToken(User user);

    string GenerateRefreshToken();
}
