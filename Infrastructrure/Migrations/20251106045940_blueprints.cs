using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructrure.Migrations
{
    /// <inheritdoc />
    public partial class blueprints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TaskCreationRule");

            migrationBuilder.AddColumn<int>(
                name: "associated_type_id",
                table: "TaskBlueprint",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "blueprint_type",
                table: "TaskBlueprint",
                type: "nvarchar(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "EventTask",
                type: "varchar(MAX)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "organizer_id",
                table: "EventTask",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "reference_entity_id",
                table: "EventTask",
                type: "varchar(100)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "reference_entity_type",
                table: "EventTask",
                type: "varchar(100)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "associated_type_id",
                table: "TaskBlueprint");

            migrationBuilder.DropColumn(
                name: "blueprint_type",
                table: "TaskBlueprint");

            migrationBuilder.DropColumn(
                name: "description",
                table: "EventTask");

            migrationBuilder.DropColumn(
                name: "organizer_id",
                table: "EventTask");

            migrationBuilder.DropColumn(
                name: "reference_entity_id",
                table: "EventTask");

            migrationBuilder.DropColumn(
                name: "reference_entity_type",
                table: "EventTask");

            migrationBuilder.CreateTable(
                name: "TaskCreationRule",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    task_blueprint_id = table.Column<int>(type: "int", nullable: false),
                    days_before_event = table.Column<int>(type: "int", nullable: false),
                    task_name_template = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    trigger_type = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    trigger_value = table.Column<string>(type: "varchar(MAX)", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_TaskCreationRule_task_blueprint_id",
                table: "TaskCreationRule",
                column: "task_blueprint_id");
        }
    }
}
