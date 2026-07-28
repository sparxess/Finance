using Finance.UserService.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Finance.UserService.Infrastructure.Persistence;

public class UserRepository(UserDbContext dbContext) : IUserRepository
{
    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var result = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return result;     
    }
        
    public async Task<User?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        var result = await dbContext.Users.FirstOrDefaultAsync(user => user.Name == name, cancellationToken);
        return result;
    }
        
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
    {
        var result = await dbContext.Users.AnyAsync(user => user.Name == name, cancellationToken);
        return result;
    }
       
    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
