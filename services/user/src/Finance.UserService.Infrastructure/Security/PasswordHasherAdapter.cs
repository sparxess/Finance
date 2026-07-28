using Finance.UserService.Domain.Users;
using Microsoft.AspNetCore.Identity;

namespace Finance.UserService.Infrastructure.Security;

public class PasswordHasherAdapter : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string passwordHash, string providedPassword)
    {
        var verificationResult = _hasher.VerifyHashedPassword(null!, passwordHash, providedPassword);
        var result = verificationResult is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;

        return result;
    }
}
