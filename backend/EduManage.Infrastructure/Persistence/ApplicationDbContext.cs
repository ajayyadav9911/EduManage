using EduManage.Domain.Entities;
using EduManage.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EduManage.Infrastructure.Persistence;

public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();

    public DbSet<Teacher> Teachers => Set<Teacher>();

    public DbSet<SchoolClass> Classes => Set<SchoolClass>();

    public DbSet<Section> Sections => Set<Section>();

    public DbSet<AcademicSession> AcademicSessions =>
        Set<AcademicSession>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureStudents(builder);
        ConfigureTeachers(builder);
        ConfigureClasses(builder);
        ConfigureSections(builder);
        ConfigureAcademicSessions(builder);
    }

    private static void ConfigureStudents(ModelBuilder builder)
    {
        builder.Entity<Student>(entity =>
        {
            entity.ToTable("students");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.AdmissionNumber)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(x => x.AdmissionNumber)
                .IsUnique();

            entity.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.LastName)
                .HasMaxLength(100);
        });
    }

    private static void ConfigureTeachers(ModelBuilder builder)
    {
        builder.Entity<Teacher>(entity =>
        {
            entity.ToTable("teachers");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.EmployeeNumber)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(x => x.EmployeeNumber)
                .IsUnique();

            entity.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.LastName)
                .HasMaxLength(100);

            entity.HasIndex(x => x.UserId)
                .IsUnique();

            entity.HasOne<ApplicationUser>()
                .WithOne()
                .HasForeignKey<Teacher>(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureClasses(ModelBuilder builder)
    {
        builder.Entity<SchoolClass>(entity =>
        {
            entity.ToTable("classes");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(x => x.Name)
                .IsUnique();
        });
    }

    private static void ConfigureSections(ModelBuilder builder)
    {
        builder.Entity<Section>(entity =>
        {
            entity.ToTable("sections");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(x => x.Class)
                .WithMany(x => x.Sections)
                .HasForeignKey(x => x.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.ClassId, x.Name })
                .IsUnique();
        });
    }

    private static void ConfigureAcademicSessions(ModelBuilder builder)
    {
        builder.Entity<AcademicSession>(entity =>
        {
            entity.ToTable("academic_sessions");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(x => x.Name)
                .IsUnique();

            entity.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_academic_sessions_dates",
                    "\"EndDate\" > \"StartDate\""));

            entity.HasIndex(x => x.IsActive)
                .IsUnique()
                .HasFilter("\"IsActive\" = TRUE");
        });
    }
}