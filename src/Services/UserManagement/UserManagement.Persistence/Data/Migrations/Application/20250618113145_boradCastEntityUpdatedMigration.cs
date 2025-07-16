using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UserManagement.Persistence.Data.Migrations.Application
{
    /// <inheritdoc />
    public partial class boradCastEntityUpdatedMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BroadcastMessages_Companies_CompanyId",
                table: "BroadcastMessages");

            migrationBuilder.AlterColumn<Guid>(
                name: "CompanyId",
                table: "BroadcastMessages",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<bool>(
                name: "IsAdvanced",
                table: "BroadcastMessages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdvisor",
                table: "BroadcastMessages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEntrepreneur",
                table: "BroadcastMessages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFreemium",
                table: "BroadcastMessages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsIntensive",
                table: "BroadcastMessages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsInvestor",
                table: "BroadcastMessages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMobileUser",
                table: "BroadcastMessages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPremium",
                table: "BroadcastMessages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStarter",
                table: "BroadcastMessages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_BroadcastMessages_Companies_CompanyId",
                table: "BroadcastMessages",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BroadcastMessages_Companies_CompanyId",
                table: "BroadcastMessages");

            migrationBuilder.DropColumn(
                name: "IsAdvanced",
                table: "BroadcastMessages");

            migrationBuilder.DropColumn(
                name: "IsAdvisor",
                table: "BroadcastMessages");

            migrationBuilder.DropColumn(
                name: "IsEntrepreneur",
                table: "BroadcastMessages");

            migrationBuilder.DropColumn(
                name: "IsFreemium",
                table: "BroadcastMessages");

            migrationBuilder.DropColumn(
                name: "IsIntensive",
                table: "BroadcastMessages");

            migrationBuilder.DropColumn(
                name: "IsInvestor",
                table: "BroadcastMessages");

            migrationBuilder.DropColumn(
                name: "IsMobileUser",
                table: "BroadcastMessages");

            migrationBuilder.DropColumn(
                name: "IsPremium",
                table: "BroadcastMessages");

            migrationBuilder.DropColumn(
                name: "IsStarter",
                table: "BroadcastMessages");

            migrationBuilder.AlterColumn<Guid>(
                name: "CompanyId",
                table: "BroadcastMessages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BroadcastMessages_Companies_CompanyId",
                table: "BroadcastMessages",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
