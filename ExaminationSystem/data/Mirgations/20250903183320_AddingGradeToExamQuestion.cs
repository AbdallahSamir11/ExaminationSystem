using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExaminationSystem.data.Mirgations
{
    /// <inheritdoc />
    public partial class AddingGradeToExamQuestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Grade",
                table: "ExamQuestions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Grade",
                table: "ExamQuestions");
        }
    }
}
