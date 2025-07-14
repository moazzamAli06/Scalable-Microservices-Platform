using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Persistence.Data.Migrations.Application
{
    /// <inheritdoc />
    public partial class RenameCompanyCategoryFieldNameMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyCategories_Categories_CatogoryId",
                table: "CompanyCategories");

            migrationBuilder.RenameColumn(
                name: "CatogoryId",
                table: "CompanyCategories",
                newName: "CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyCategories_CatogoryId",
                table: "CompanyCategories",
                newName: "IX_CompanyCategories_CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyCategories_Categories_CategoryId",
                table: "CompanyCategories",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyCategories_Categories_CategoryId",
                table: "CompanyCategories");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "CompanyCategories",
                newName: "CatogoryId");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyCategories_CategoryId",
                table: "CompanyCategories",
                newName: "IX_CompanyCategories_CatogoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyCategories_Categories_CatogoryId",
                table: "CompanyCategories",
                column: "CatogoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
