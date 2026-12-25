using EduManage.Application.Common.Interfaces;
using EduManage.Application.Students.DTOs;
using EduManage.Application.Students.Interfaces;
using EduManage.Domain.Entities;
using EduManage.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduManage.Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly ApplicationDbContext _context;
    private readonly IReferenceNumberGenerator _referenceNumberGenerator;

    public StudentService(
        ApplicationDbContext context,
        IReferenceNumberGenerator referenceNumberGenerator)
    {
        _context = context;
        _referenceNumberGenerator = referenceNumberGenerator;
    }

    public async Task<StudentResponse> RegisterAsync(
        StudentRegistrationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var firstName = request.FirstName?.Trim();
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("First name is required.", nameof(request));
        }

        if (firstName.Length > 100)
        {
            throw new ArgumentException(
                "First name cannot exceed 100 characters.",
                nameof(request));
        }

        var lastName = string.IsNullOrWhiteSpace(request.LastName)
            ? null
            : request.LastName.Trim();

        if (lastName?.Length > 100)
        {
            throw new ArgumentException(
                "Last name cannot exceed 100 characters.",
                nameof(request));
        }

        var student = new Student
        {
            Id = Guid.NewGuid(),
            AdmissionNumber = await _referenceNumberGenerator
                .GenerateStudentAdmissionNumberAsync(cancellationToken),
            FirstName = firstName,
            LastName = lastName,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _context.Students.Add(student);
        await _context.SaveChangesAsync(cancellationToken);

        return new StudentResponse
        {
            Id = student.Id,
            AdmissionNumber = student.AdmissionNumber,
            FirstName = student.FirstName,
            LastName = student.LastName,
            IsActive = student.IsActive,
            CreatedAt = student.CreatedAt
        };
    }
}
