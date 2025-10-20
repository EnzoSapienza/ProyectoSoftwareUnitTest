using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructrure.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Album");

            migrationBuilder.DropTable(
                name: "Artista");

            migrationBuilder.DropTable(
                name: "Genero");

            migrationBuilder.CreateTable(
                name: "TaskBlueprint",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    Description = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    Associated_Service_Id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskBlueprint", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventTask",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Event_Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    Due_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    Result = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Blueprint_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventTask", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventTask_TaskBlueprint_Blueprint_Id",
                        column: x => x.Blueprint_Id,
                        principalTable: "TaskBlueprint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TaskCreationRule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Trigger_Type = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    Trigger_Value = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    Days_Before_Event = table.Column<int>(type: "int", nullable: false),
                    TaskNameTemplate = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    Task_Blueprint_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskCreationRule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskCreationRule_TaskBlueprint_Task_Blueprint_Id",
                        column: x => x.Task_Blueprint_Id,
                        principalTable: "TaskBlueprint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Task_Reference",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Entity_Id = table.Column<int>(type: "int", nullable: false),
                    Entity_Type = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    Event_Task_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Task_Reference", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Task_Reference_EventTask_Event_Task_Id",
                        column: x => x.Event_Task_Id,
                        principalTable: "EventTask",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventTask_Blueprint_Id",
                table: "EventTask",
                column: "Blueprint_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Task_Reference_Event_Task_Id",
                table: "Task_Reference",
                column: "Event_Task_Id");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCreationRule_Task_Blueprint_Id",
                table: "TaskCreationRule",
                column: "Task_Blueprint_Id");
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

            migrationBuilder.CreateTable(
                name: "Artista",
                columns: table => new
                {
                    ArtistaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artista", x => x.ArtistaId);
                });

            migrationBuilder.CreateTable(
                name: "Genero",
                columns: table => new
                {
                    GeneroId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genero", x => x.GeneroId);
                });

            migrationBuilder.CreateTable(
                name: "Album",
                columns: table => new
                {
                    AlbumId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArtistaId = table.Column<int>(type: "int", nullable: false),
                    GeneroId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Album", x => x.AlbumId);
                    table.ForeignKey(
                        name: "FK_Album_Artista_ArtistaId",
                        column: x => x.ArtistaId,
                        principalTable: "Artista",
                        principalColumn: "ArtistaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Album_Genero_GeneroId",
                        column: x => x.GeneroId,
                        principalTable: "Genero",
                        principalColumn: "GeneroId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Artista",
                columns: new[] { "ArtistaId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Michael Jackson" },
                    { 2, "Bruno Mars" },
                    { 3, "Si lees esto vas a promocionar Proyecto Software" },
                    { 4, "Se me acabaron las ganas de buscar mas artistas XD" }
                });

            migrationBuilder.InsertData(
                table: "Genero",
                columns: new[] { "GeneroId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Pop" },
                    { 2, "Rock" },
                    { 3, "Electronica" },
                    { 4, "Jazz" }
                });

            migrationBuilder.InsertData(
                table: "Album",
                columns: new[] { "AlbumId", "ArtistaId", "GeneroId", "Nombre" },
                values: new object[,]
                {
                    { 1, 1, 1, "Thriller" },
                    { 2, 2, 2, "24k Magic" },
                    { 3, 3, 3, "Usa tu imaginacion para este" },
                    { 4, 4, 4, "Tambien se me fueron las ganas de buscar albumes" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Album_ArtistaId",
                table: "Album",
                column: "ArtistaId");

            migrationBuilder.CreateIndex(
                name: "IX_Album_GeneroId",
                table: "Album",
                column: "GeneroId");
        }
    }
}
