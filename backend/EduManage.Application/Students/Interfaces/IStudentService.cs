
using EduManage.Application.Students.DTOs;

namespace EduManage.Application.Students.Interfaces;

public interface IStudentService
{
    Task<StudentResponse> RegisterAsync(
        StudentRegistrationRequest request,
        CancellationToken cancellationToken = default);
}
