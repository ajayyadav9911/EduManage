
using EduManage.Application.Students.DTOs;

namespace EduManage.Application.Students.Interfaces;

public interface IStudentService
{
    Task<StudentResponse> RegisterAsync(
        StudentRegistrationRequest request,
        CancellationToken cancellationToken = default);

    Task<StudentResponse?> GetStudentByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<StudentResponse?> UpdateAsync(
        Guid id,
        StudentUpdateRequest request,
        CancellationToken cancellationToken = default);

    Task<StudentResponse?> SetActiveStatusAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<StudentResponse>> GetStudentsAsync(
        StudentQueryParameters parameters,
        CancellationToken cancellationToken = default);
}
