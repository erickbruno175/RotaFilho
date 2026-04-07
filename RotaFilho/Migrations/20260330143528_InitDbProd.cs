using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RotaFilho.Migrations
{
    /// <inheritdoc />
    public partial class InitDbProd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CodigoAtivacao",
                table: "Dispositivos",
                newName: "Modelo");

            migrationBuilder.CreateTable(
                name: "StatusDispositivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DispositivoId = table.Column<int>(type: "int", nullable: false),
                    NivelBateria = table.Column<int>(type: "int", nullable: false),
                    Carregando = table.Column<bool>(type: "bit", nullable: false),
                    Online = table.Column<bool>(type: "bit", nullable: false),
                    UltimaAtualizacao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusDispositivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StatusDispositivos_Dispositivos_DispositivoId",
                        column: x => x.DispositivoId,
                        principalTable: "Dispositivos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StatusDispositivos_DispositivoId",
                table: "StatusDispositivos",
                column: "DispositivoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StatusDispositivos");

            migrationBuilder.RenameColumn(
                name: "Modelo",
                table: "Dispositivos",
                newName: "CodigoAtivacao");
        }
    }
}
