namespace Finance.UserService.Api.Requests;

public class LogoutRequest
{
    public string RefreshToken { get; init; } = string.Empty;
}
