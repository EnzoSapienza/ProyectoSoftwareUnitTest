using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructrure.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TaskBlueprint",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    description = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    associated_service_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskBlueprint", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "EventTask",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    event_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    due_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    result = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    blueprint_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventTask", x => x.id);
                    table.ForeignKey(
                        name: "FK_EventTask_TaskBlueprint_blueprint_id",
                        column: x => x.blueprint_id,
                        principalTable: "TaskBlueprint",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaskCreationRule",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    trigger_type = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    trigger_value = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    days_before_event = table.Column<int>(type: "int", nullable: false),
                    task_name_template = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    task_blueprint_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskCreationRule", x => x.id);
                    table.ForeignKey(
                        name: "FK_TaskCreationRule_TaskBlueprint_task_blueprint_id",
                        column: x => x.task_blueprint_id,
                        principalTable: "TaskBlueprint",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Task_Reference",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    entity_id = table.Column<int>(type: "int", nullable: false),
                    entity_type = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    task_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Task_Reference", x => x.id);
                    table.ForeignKey(
                        name: "FK_Task_Reference_EventTask_task_id",
                        column: x => x.task_id,
                        principalTable: "EventTask",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventTask_blueprint_id",
                table: "EventTask",
                column: "blueprint_id");

            migrationBuilder.CreateIndex(
                name: "IX_Task_Reference_task_id",
                table: "Task_Reference",
                column: "task_id");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCreationRule_task_blueprint_id",
                table: "TaskCreationRule",
                column: "task_blueprint_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Task_Reference");

            migrationBuilder.DropTable(
                name: "TaskCreationRule");

            migrationBuilder.DropTable(
                name: "EventTask");

            migrationBuilder.DropTable(
                name: "TaskBlueprint");
        }
    }
}
