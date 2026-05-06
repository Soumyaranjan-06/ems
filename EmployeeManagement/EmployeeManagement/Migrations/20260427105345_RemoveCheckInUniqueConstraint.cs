using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagement.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCheckInUniqueConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CheckInOuts_EmployeeId_Date",
                table: "CheckInOuts");

            migrationBuilder.CreateIndex(
                name: "IX_CheckInOuts_EmployeeId_Date",
                table: "CheckInOuts",
                columns: new[] { "EmployeeId", "Date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CheckInOuts_EmployeeId_Date",
                table: "CheckInOuts");

            migrationBuilder.CreateIndex(
                name: "IX_CheckInOuts_EmployeeId_Date",
                table: "CheckInOuts",
                columns: new[] { "EmployeeId", "Date" },
                unique: true);
        }
    }
}
