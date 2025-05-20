using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Network.Persistence.Data.Migrations.Application
{
    /// <inheritdoc />
    public partial class advisorFieldIntroduced : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AdvisorId",
                table: "Users",
                type: "uuid",
                nullable: true);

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

            migrationBuilder.DropColumn(
                name: "AdvisorId",
                table: "Users");
        }
    }
}
