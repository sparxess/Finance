using Finance.Shared.Exceptions;
using Finance.UserService.Domain.Users;
using MediatR;

namespace Finance.UserService.Application.Users.Commands;

public class LogoutCommandHandler(IRefreshTokenRepository refreshTokenRepository) : IRequestHandler<LogoutCommand>
{
    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await refreshTokenRepository
            .GetActiveAsync(request.UserId, request.RefreshToken, cancellationToken);
        if (refreshToken is null)
        {
            throw new NotFoundException("Refresh-токен не найден или уже отозван.");
        }      

        await refreshTokenRepository.RevokeAsync(refreshToken, cancellationToken);
    }
}
