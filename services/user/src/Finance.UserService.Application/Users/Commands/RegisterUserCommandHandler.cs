using Finance.Shared.Exceptions;
using Finance.UserService.Application.Users.Responses;
using Finance.UserService.Domain.Users;
using MediatR;

namespace Finance.UserService.Application.Users.Commands;

public class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher) : IRequestHandler<RegisterUserCommand, RegisterUserResponse>
{
    public async Task<RegisterUserResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsByNameAsync(request.Name, cancellationToken))
        {
            throw new ConflictException($"Пользователь '{request.Name}' уже существует.");
        }     

        var passwordHash = passwordHasher.Hash(request.Password);
        var user = User.Create(request.Name, passwordHash);

        await userRepository.AddAsync(user, cancellationToken);
        var result = new RegisterUserResponse 
        { 
            UserId = user.Id,
            Name = user.Name 
        };

        return result;
    }
}
