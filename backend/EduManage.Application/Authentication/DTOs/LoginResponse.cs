
namespace EduManage.Application.Authentication.DTOs;

public class LoginResponse
{
    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public DateTimeOffset ExpiresAt { get; set; }

    public Guid UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public IList<string> Roles { get; set; } = [];
}
