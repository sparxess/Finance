namespace Finance.UserService.Domain.Users;

public class User
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;

    public static User Create(string name, string passwordHash) =>
        new() 
        { 
            Name = name,
            Password = passwordHash 
        };
}
