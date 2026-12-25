namespace EduManage.Domain.Entities;

public class Section
{
    public Guid Id { get; set; }

    public Guid ClassId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public SchoolClass? Class { get; set; }
}