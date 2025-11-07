using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructrure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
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
                    days_before_event = table.Column<int>(type: "int", nullable: false),
                    blueprint_type = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    associated_type_id = table.Column<int>(type: "int", nullable: true),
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
                    organizer_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    event_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    description = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    due_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    status = table.Column<string>(type: "varchar(MAX)", maxLength: 50, nullable: false),
                    result = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    reference_entity_type = table.Column<string>(type: "varchar(100)", nullable: true),
                    reference_entity_id = table.Column<string>(type: "varchar(100)", nullable: true),
                    blueprint_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventTask", x => x.id);
                    table.ForeignKey(
                        name: "FK_EventTask_TaskBlueprint_blueprint_id",
                        column: x => x.blueprint_id,
                        principalTable: "TaskBlueprint",
                        principalColumn: "id");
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Task_Reference");

            migrationBuilder.DropTable(
                name: "EventTask");

            migrationBuilder.DropTable(
                name: "TaskBlueprint");
        }
    }
}
