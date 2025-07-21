using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Persistence.Data.Migrations.Application
{
    /// <inheritdoc />
    public partial class CompanyFavouriteEntityIntroductionMigrationSecond : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyFavourite_Companies_CompanyId",
                table: "CompanyFavourite");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyFavourite_Users_UserId",
                table: "CompanyFavourite");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyFavourite",
                table: "CompanyFavourite");

            migrationBuilder.RenameTable(
                name: "CompanyFavourite",
                newName: "CompanyFavourites");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyFavourite_UserId",
                table: "CompanyFavourites",
                newName: "IX_CompanyFavourites_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyFavourites",
                table: "CompanyFavourites",
                columns: new[] { "CompanyId", "UserId" });

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyFavourites_Companies_CompanyId",
                table: "CompanyFavourites",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyFavourites_Users_UserId",
                table: "CompanyFavourites",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyFavourites_Companies_CompanyId",
                table: "CompanyFavourites");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyFavourites_Users_UserId",
                table: "CompanyFavourites");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyFavourites",
                table: "CompanyFavourites");

            migrationBuilder.RenameTable(
                name: "CompanyFavourites",
                newName: "CompanyFavourite");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyFavourites_UserId",
                table: "CompanyFavourite",
                newName: "IX_CompanyFavourite_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyFavourite",
                table: "CompanyFavourite",
                columns: new[] { "CompanyId", "UserId" });

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyFavourite_Companies_CompanyId",
                table: "CompanyFavourite",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyFavourite_Users_UserId",
                table: "CompanyFavourite",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
