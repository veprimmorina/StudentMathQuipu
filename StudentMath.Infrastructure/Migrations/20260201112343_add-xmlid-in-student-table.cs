using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentMath.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addxmlidinstudenttable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "XmlId",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "XmlId",
                table: "Students");
        }
    }
}
