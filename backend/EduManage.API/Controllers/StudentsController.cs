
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
}
