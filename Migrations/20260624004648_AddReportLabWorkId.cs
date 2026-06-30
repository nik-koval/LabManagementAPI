using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIproject.Migrations
{
    /// <inheritdoc />
    public partial class AddReportLabWorkId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LabWorkId",
                table: "Reports",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LabWorkId",
                table: "Reports");
        }
    }
}
