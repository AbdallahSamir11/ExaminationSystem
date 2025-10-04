using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExaminationSystem.data.Mirgations
{
    /// <inheritdoc />
    public partial class AddingGradeToStudentExam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Grade",
                table: "StudentCourse");

            migrationBuilder.AddColumn<decimal>(
                name: "Grade",
                table: "StudentExam",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Grade",
                table: "StudentExam");

            migrationBuilder.AddColumn<decimal>(
                name: "Grade",
                table: "StudentCourse",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
