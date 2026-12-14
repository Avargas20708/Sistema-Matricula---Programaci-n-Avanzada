using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace ProyectoFinal_VargasAnaCarolina.Data.Migrations
{
    /// <inheritdoc/>
    public partial class EntregaFinalFirebaseGrupos : Migration
    {
        /// <inheritdoc/>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_DetallesMatricula_GrupoId", table: "DetallesMatricula");
            migrationBuilder.AddColumn<int>(name: "Dia", table: "Grupos", type: "int", nullable: false, defaultValue: 0);
            migrationBuilder.AddColumn<int>(name: "FinMinutos", table: "Grupos", type: "int", nullable: false, defaultValue: 600);
            migrationBuilder.AddColumn<int>(name: "InicioMinutos", table: "Grupos", type: "int", nullable: false, defaultValue: 480);
            migrationBuilder.AddColumn<string>(name: "UserId", table: "Docentes", type: "nvarchar(450)", nullable: true);
            migrationBuilder.CreateTable(name: "ProgramasCurso", columns: table => new { Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"), CursoId = table.Column<int>(type: "int", nullable: false), NombreOriginal = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false), ObjetoStorage = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false), Bytes = table.Column<long>(type: "bigint", nullable: false), FechaUtc = table.Column<DateTime>(type: "datetime2", nullable: false) }, constraints: table =>
            {
                table.PrimaryKey("PK_ProgramasCurso", x => x.Id);
                table.ForeignKey(name: "FK_ProgramasCurso_Cursos_CursoId", column: x => x.CursoId, principalTable: "Cursos", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            });
            migrationBuilder.CreateIndex(name: "IX_Docentes_UserId", table: "Docentes", column: "UserId", unique: true, filter: "[UserId] IS NOT NULL");
            migrationBuilder.CreateIndex(name: "IX_DetallesMatricula_GrupoId_Estado", table: "DetallesMatricula", columns: new[] { "GrupoId", "Estado" });
            migrationBuilder.CreateIndex(name: "IX_ProgramasCurso_CursoId", table: "ProgramasCurso", column: "CursoId", unique: true);
            migrationBuilder.AddForeignKey(name: "FK_Docentes_AspNetUsers_UserId", table: "Docentes", column: "UserId", principalTable: "AspNetUsers", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc/>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Docentes_AspNetUsers_UserId", table: "Docentes");
            migrationBuilder.DropTable(name: "ProgramasCurso");
            migrationBuilder.DropIndex(name: "IX_Docentes_UserId", table: "Docentes");
            migrationBuilder.DropIndex(name: "IX_DetallesMatricula_GrupoId_Estado", table: "DetallesMatricula");
            migrationBuilder.DropColumn(name: "Dia", table: "Grupos");
            migrationBuilder.DropColumn(name: "FinMinutos", table: "Grupos");
            migrationBuilder.DropColumn(name: "InicioMinutos", table: "Grupos");
            migrationBuilder.DropColumn(name: "UserId", table: "Docentes");
            migrationBuilder.CreateIndex(name: "IX_DetallesMatricula_GrupoId", table: "DetallesMatricula", column: "GrupoId");
        }
    }
}
