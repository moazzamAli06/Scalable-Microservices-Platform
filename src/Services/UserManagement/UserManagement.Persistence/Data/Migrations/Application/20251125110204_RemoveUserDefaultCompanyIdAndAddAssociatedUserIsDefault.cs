using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Persistence.Data.Migrations.Application
{
    /// <inheritdoc />
    public partial class RemoveUserDefaultCompanyIdAndAddAssociatedUserIsDefault : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultCompanyId",
                table: "Users");

            migrationBuilder.AddColumn<bool>(
                name: "IsDefault",
                table: "AssociatedUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDefault",
                table: "AssociatedUsers");

            migrationBuilder.AddColumn<Guid>(
                name: "DefaultCompanyId",
                table: "Users",
                type: "uuid",
                nullable: true);
        }
    }
}
