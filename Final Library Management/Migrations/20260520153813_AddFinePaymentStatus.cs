using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Final_Library_Management.Migrations
{
    /// <inheritdoc />
    public partial class AddFinePaymentStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPaid",
                table: "Fines",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPaid",
                table: "Fines");
        }
    }
}
