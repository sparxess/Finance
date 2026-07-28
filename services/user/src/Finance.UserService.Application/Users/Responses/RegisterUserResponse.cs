namespace Finance.UserService.Application.Users.Responses;

public class RegisterUserResponse
{
    public int UserId { get; init; }
    public string Name { get; init; } = string.Empty;
}
