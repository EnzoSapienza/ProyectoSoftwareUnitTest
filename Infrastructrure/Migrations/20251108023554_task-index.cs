using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructrure.Migrations
{
    /// <inheritdoc />
    public partial class taskindex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_EventTask_event_id_blueprint_id",
                table: "EventTask",
                columns: new[] { "event_id", "blueprint_id" },
                unique: true,
                filter: "[blueprint_id] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EventTask_event_id_blueprint_id",
                table: "EventTask");
        }
    }
}
