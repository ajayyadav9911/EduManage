
using EduManage.Application.Common.Interfaces;
using EduManage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduManage.Infrastructure.Services;

public class ReferenceNumberGenerator : IReferenceNumberGenerator
{
    private readonly ApplicationDbContext _context;

    public ReferenceNumberGenerator(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateStudentAdmissionNumberAsync(
        CancellationToken cancellationToken = default)
    {
        var number = await GetNextSequenceValueAsync(
            "student_admission_number_seq",
            cancellationToken);

        return $"STU-{DateTime.UtcNow.Year}-{number:D4}";
    }

    public async Task<string> GenerateTeacherEmployeeNumberAsync(
        CancellationToken cancellationToken = default)
    {
        var number = await GetNextSequenceValueAsync(
            "teacher_employee_number_seq",
            cancellationToken);

        return $"TCH-{DateTime.UtcNow.Year}-{number:D4}";
    }

    private async Task<long> GetNextSequenceValueAsync(
        string sequenceName,
        CancellationToken cancellationToken)
    {
        // Sequence names are supplied only by our internal methods.
        var sql = $"SELECT nextval('{sequenceName}') AS \"Value\"";

        return await _context.Database
            .SqlQueryRaw<long>(sql)
            .SingleAsync(cancellationToken);
    }
}
