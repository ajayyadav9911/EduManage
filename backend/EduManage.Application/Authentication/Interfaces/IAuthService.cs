
using EduManage.Application.Authentication.DTOs;

namespace EduManage.Application.Authentication.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}
