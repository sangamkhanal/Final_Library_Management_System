using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Final_Library_Management.Migrations
{
    /// <inheritdoc />
    public partial class AddReasonToFine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Status",
                table: "Fines",
                newName: "Reason");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Reason",
                table: "Fines",
                newName: "Status");
        }
    }
}
