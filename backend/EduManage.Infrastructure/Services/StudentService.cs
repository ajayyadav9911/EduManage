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

        var (firstName, lastName) = ValidateAndNormalizeNames(
            request.FirstName,
            request.LastName);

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

    public async Task<StudentResponse?> GetStudentByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var student = await _context.Students
            .AsNoTracking()
            .SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

        return student is null ? null : ToResponse(student);
    }

    public async Task<StudentResponse?> UpdateAsync(
        Guid id,
        StudentUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var (firstName, lastName) = ValidateAndNormalizeNames(
            request.FirstName,
            request.LastName);

        var student = await _context.Students
            .SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (student is null)
        {
            return null;
        }

        student.FirstName = firstName;
        student.LastName = lastName;

        await _context.SaveChangesAsync(cancellationToken);
        return ToResponse(student);
    }

    public async Task<StudentResponse?> SetActiveStatusAsync(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var student = await _context.Students
            .SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

        if (student is null)
        {
            return null;
        }

        student.IsActive = isActive;
        await _context.SaveChangesAsync(cancellationToken);

        return ToResponse(student);
    }

    public async Task<PagedResponse<StudentResponse>> GetStudentsAsync(
        StudentQueryParameters parameters,
        CancellationToken cancellationToken = default)
    {
        // Validate pagination parameters
        var pageNumber = Math.Max(1, parameters.PageNumber);
        var pageSize = Math.Clamp(parameters.PageSize, 1, 100);

        // Start with the active student query
        var query = _context.Students
            .AsNoTracking()
            .AsQueryable();

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var search = $"%{parameters.Search.Trim()}%";

            query = query.Where(s =>
                EF.Functions.ILike(s.AdmissionNumber, search) ||
                EF.Functions.ILike(s.FirstName, search) ||
                (s.LastName != null &&
                 EF.Functions.ILike(s.LastName, search)));
        }

        // Get total matching records before pagination
        var totalCount = await query.CountAsync(cancellationToken);

        // Get records for the requested page
        var students = await query
            .OrderByDescending(s => s.CreatedAt)
            .ThenBy(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StudentResponse
            {
                Id = s.Id,
                AdmissionNumber = s.AdmissionNumber,
                FirstName = s.FirstName,
                LastName = s.LastName,
                IsActive = s.IsActive,
                CreatedAt = s.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return new PagedResponse<StudentResponse>
        {
            Items = students,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    private static (string FirstName, string? LastName) ValidateAndNormalizeNames(
        string? firstNameValue,
        string? lastNameValue)
    {
        var firstName = firstNameValue?.Trim();
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("First name is required.", "FirstName");
        }

        if (firstName.Length > 100)
        {
            throw new ArgumentException(
                "First name cannot exceed 100 characters.",
                "FirstName");
        }

        var lastName = string.IsNullOrWhiteSpace(lastNameValue)
            ? null
            : lastNameValue.Trim();

        if (lastName?.Length > 100)
        {
            throw new ArgumentException(
                "Last name cannot exceed 100 characters.",
                "LastName");
        }

        return (firstName, lastName);
    }

    private static StudentResponse ToResponse(Student student) => new()
    {
        Id = student.Id,
        AdmissionNumber = student.AdmissionNumber,
        FirstName = student.FirstName,
        LastName = student.LastName,
        IsActive = student.IsActive,
        CreatedAt = student.CreatedAt
    };

}
