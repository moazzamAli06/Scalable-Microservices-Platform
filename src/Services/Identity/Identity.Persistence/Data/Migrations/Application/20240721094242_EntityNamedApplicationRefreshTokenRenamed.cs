using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Persistence.Data.Migrations.Application
{
    /// <inheritdoc />
    public partial class EntityNamedApplicationRefreshTokenRenamed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationRefreshToken_AspNetUsers_UserId",
                table: "ApplicationRefreshToken");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ApplicationRefreshToken",
                table: "ApplicationRefreshToken");

            migrationBuilder.RenameTable(
                name: "ApplicationRefreshToken",
                newName: "AspNetRefreshToken");

            migrationBuilder.RenameIndex(
                name: "IX_ApplicationRefreshToken_UserId",
                table: "AspNetRefreshToken",
                newName: "IX_AspNetRefreshToken_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRefreshToken",
                table: "AspNetRefreshToken",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRefreshToken_AspNetUsers_UserId",
                table: "AspNetRefreshToken",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRefreshToken_AspNetUsers_UserId",
                table: "AspNetRefreshToken");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRefreshToken",
                table: "AspNetRefreshToken");

            migrationBuilder.RenameTable(
                name: "AspNetRefreshToken",
                newName: "ApplicationRefreshToken");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRefreshToken_UserId",
                table: "ApplicationRefreshToken",
                newName: "IX_ApplicationRefreshToken_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ApplicationRefreshToken",
                table: "ApplicationRefreshToken",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationRefreshToken_AspNetUsers_UserId",
                table: "ApplicationRefreshToken",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
