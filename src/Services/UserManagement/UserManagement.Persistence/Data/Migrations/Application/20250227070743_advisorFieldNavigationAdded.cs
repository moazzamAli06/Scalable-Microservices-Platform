using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Persistence.Data.Migrations.Application
{
    /// <inheritdoc />
    public partial class advisorFieldNavigationAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Users_AdvisorId",
                table: "Users",
                column: "AdvisorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Users_AdvisorId",
                table: "Users",
                column: "AdvisorId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Users_AdvisorId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_AdvisorId",
                table: "Users");
        }
    }
}
