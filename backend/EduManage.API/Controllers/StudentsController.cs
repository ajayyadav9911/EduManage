
using EduManage.Application.Students.DTOs;
using EduManage.Application.Students.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EduManage.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpPost]
    public async Task<IActionResult> Register(
        [FromBody] StudentRegistrationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _studentService.RegisterAsync(
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetStudents(
        [FromQuery] StudentQueryParameters parameters,
        CancellationToken cancellationToken)
    {
        var result = await _studentService.GetStudentsAsync(
            parameters,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetStudentById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var student = await _studentService.GetStudentByIdAsync(
            id,
            cancellationToken);

        return student is null ? NotFound() : Ok(student);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateStudent(
        Guid id,
        [FromBody] StudentUpdateRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var student = await _studentService.UpdateAsync(
                id,
                request,
                cancellationToken);

            return student is null ? NotFound() : Ok(student);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPatch("{id:guid}/activate")]
    public Task<IActionResult> ActivateStudent(
        Guid id,
        CancellationToken cancellationToken) =>
        SetStudentActiveStatus(id, true, cancellationToken);

    [HttpPatch("{id:guid}/deactivate")]
    public Task<IActionResult> DeactivateStudent(
        Guid id,
        CancellationToken cancellationToken) =>
        SetStudentActiveStatus(id, false, cancellationToken);

    private async Task<IActionResult> SetStudentActiveStatus(
        Guid id,
        bool isActive,
        CancellationToken cancellationToken)
    {
        var student = await _studentService.SetActiveStatusAsync(
            id,
            isActive,
            cancellationToken);

        return student is null ? NotFound() : Ok(student);
    }

}
