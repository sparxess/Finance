namespace Finance.UserService.Domain.Users;

public interface IUserRepository
{
    Task<User?> GetByNameAsync(string name, CancellationToken cancellationToken);

    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);

    Task AddAsync(User user, CancellationToken cancellationToken);
}
