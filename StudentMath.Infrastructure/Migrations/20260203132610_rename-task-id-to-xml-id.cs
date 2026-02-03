using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentMath.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class renametaskidtoxmlid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaskId",
                table: "Tasks");

            migrationBuilder.AddColumn<int>(
                name: "XmlId",
                table: "Tasks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "XmlId",
                table: "Tasks");

            migrationBuilder.AddColumn<string>(
                name: "TaskId",
                table: "Tasks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
