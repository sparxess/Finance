using MediatR;

namespace Finance.UserService.Application.Users.Commands;

public class LogoutCommand : IRequest
{
    public int UserId { get; init; }
    public string RefreshToken { get; init; } = string.Empty;
}
