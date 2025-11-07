using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructrure.Migrations
{
    /// <inheritdoc />
    public partial class blueprint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventTask_TaskBlueprint_blueprint_id",
                table: "EventTask");

            migrationBuilder.AddColumn<int>(
                name: "days_before_event",
                table: "TaskBlueprint",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "due_date",
                table: "EventTask",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<int>(
                name: "blueprint_id",
                table: "EventTask",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_EventTask_TaskBlueprint_blueprint_id",
                table: "EventTask",
                column: "blueprint_id",
                principalTable: "TaskBlueprint",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventTask_TaskBlueprint_blueprint_id",
                table: "EventTask");

            migrationBuilder.DropColumn(
                name: "days_before_event",
                table: "TaskBlueprint");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "due_date",
                table: "EventTask",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "blueprint_id",
                table: "EventTask",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EventTask_TaskBlueprint_blueprint_id",
                table: "EventTask",
                column: "blueprint_id",
                principalTable: "TaskBlueprint",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
