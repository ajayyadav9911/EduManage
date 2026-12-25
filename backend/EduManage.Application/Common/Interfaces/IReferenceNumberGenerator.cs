namespace EduManage.Application.Common.Interfaces;

public interface IReferenceNumberGenerator
{
    Task<string> GenerateStudentAdmissionNumberAsync(
        CancellationToken cancellationToken = default);

    Task<string> GenerateTeacherEmployeeNumberAsync(
        CancellationToken cancellationToken = default);
}