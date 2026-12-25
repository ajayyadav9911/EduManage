
namespace EduManage.Application.Students.DTOs;

public class StudentQueryParameters
{
    public string? Search { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
