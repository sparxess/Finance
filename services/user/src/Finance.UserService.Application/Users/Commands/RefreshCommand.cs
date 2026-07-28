using Finance.UserService.Application.Users.Responses;
using MediatR;

namespace Finance.UserService.Application.Users.Commands;

public class RefreshCommand : IRequest<RefreshResponse>
{
    public string RefreshToken { get; init; } = string.Empty;
}
