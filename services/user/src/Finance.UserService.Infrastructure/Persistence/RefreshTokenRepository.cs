using Finance.UserService.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Finance.UserService.Infrastructure.Persistence;

public class RefreshTokenRepository(UserDbContext dbContext) : IRefreshTokenRepository
{
    public async Task AddAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken)
    {
        dbContext.RefreshTokens.Add(refreshToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<RefreshToken?> GetActiveAsync(
        int userId, string token,
        CancellationToken cancellationToken)
    {
        var result = await dbContext.RefreshTokens.FirstOrDefaultAsync(
            refreshToken => refreshToken.UserId == userId
                            && refreshToken.Token == token
                            && refreshToken.RevokedAt == null
                            && refreshToken.ExpiresAt > DateTime.UtcNow,
            cancellationToken);

        return result;
    }
        
    public async Task RevokeAsync(
        RefreshToken refreshToken,
        CancellationToken cancellationToken)
    {
        refreshToken.Revoke();
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<RefreshToken?> GetActiveByTokenAsync(
        string token,
        CancellationToken cancellationToken)
    {
        var result = await dbContext.RefreshTokens.FirstOrDefaultAsync(
            refreshToken => refreshToken.Token == token 
                            && refreshToken.RevokedAt == null 
                            && refreshToken.ExpiresAt > DateTime.UtcNow,
            cancellationToken);

        return result;
    }      
}
