using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UFC.Events.Manager.API.Migrations
{
    /// <inheritdoc />
    public partial class AddFightsToEvents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "fights",
                table: "events",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "fights",
                table: "events");
        }
    }
}
