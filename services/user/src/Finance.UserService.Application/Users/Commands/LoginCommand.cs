using Finance.UserService.Application.Users.Responses;
using MediatR;

namespace Finance.UserService.Application.Users.Commands;

public class LoginCommand : IRequest<LoginResponse>
{
    public string Name { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
