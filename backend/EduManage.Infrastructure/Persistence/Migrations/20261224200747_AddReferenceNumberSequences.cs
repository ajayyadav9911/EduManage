using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduManage.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReferenceNumberSequences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
    CREATE SEQUENCE student_admission_number_seq
    START WITH 1
    INCREMENT BY 1;
    """);

            migrationBuilder.Sql("""
    CREATE SEQUENCE teacher_employee_number_seq
    START WITH 1
    INCREMENT BY 1;
    """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
    "DROP SEQUENCE IF EXISTS student_admission_number_seq;");

            migrationBuilder.Sql(
                "DROP SEQUENCE IF EXISTS teacher_employee_number_seq;");
        }
    }
}
