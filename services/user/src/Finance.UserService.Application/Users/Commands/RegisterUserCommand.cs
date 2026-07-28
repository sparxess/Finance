using Finance.UserService.Application.Users.Responses;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Finance.UserService.Application.Users.Commands;

public class RegisterUserCommand : IRequest<RegisterUserResponse>
{
    [Required]
    [MaxLength(256)]
    public string Name { get; init; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; init; } = string.Empty;
}
