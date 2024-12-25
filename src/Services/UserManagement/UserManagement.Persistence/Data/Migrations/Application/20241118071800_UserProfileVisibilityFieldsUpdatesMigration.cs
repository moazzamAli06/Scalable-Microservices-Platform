using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Persistence.Data.Migrations.Application
{
    /// <inheritdoc />
    public partial class UserProfileVisibilityFieldsUpdatesMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEmailVisible",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsPhoneNumberVisible",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsSocialMediaUrlVisible",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "ProfileVisibility",
                table: "Users",
                newName: "ProfileImageVisibility");

            migrationBuilder.AddColumn<int>(
                name: "EmailVisibility",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PhoneNumberVisibility",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmailVisibility",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PhoneNumberVisibility",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "ProfileImageVisibility",
                table: "Users",
                newName: "ProfileVisibility");

            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVisible",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPhoneNumberVisible",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSocialMediaUrlVisible",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
