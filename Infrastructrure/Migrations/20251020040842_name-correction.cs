using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructrure.Migrations
{
    /// <inheritdoc />
    public partial class namecorrection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Task_Reference_EventTask_Event_Task_Id",
                table: "Task_Reference");

            migrationBuilder.RenameColumn(
                name: "TaskNameTemplate",
                table: "TaskCreationRule",
                newName: "Task_Name_Template");

            migrationBuilder.RenameColumn(
                name: "Event_Task_Id",
                table: "Task_Reference",
                newName: "Task_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Task_Reference_Event_Task_Id",
                table: "Task_Reference",
                newName: "IX_Task_Reference_Task_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Task_Reference_EventTask_Task_Id",
                table: "Task_Reference",
                column: "Task_Id",
                principalTable: "EventTask",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Task_Reference_EventTask_Task_Id",
                table: "Task_Reference");

            migrationBuilder.RenameColumn(
                name: "Task_Name_Template",
                table: "TaskCreationRule",
                newName: "TaskNameTemplate");

            migrationBuilder.RenameColumn(
                name: "Task_Id",
                table: "Task_Reference",
                newName: "Event_Task_Id");

            migrationBuilder.RenameIndex(
                name: "IX_Task_Reference_Task_Id",
                table: "Task_Reference",
                newName: "IX_Task_Reference_Event_Task_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Task_Reference_EventTask_Event_Task_Id",
                table: "Task_Reference",
                column: "Event_Task_Id",
                principalTable: "EventTask",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
