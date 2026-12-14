using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace ProyectoFinal_VargasAnaCarolina.Data.Migrations
{
    /// <inheritdoc/>
    public partial class PermitirCursosDirectosEnMatricula : Migration
    {
        /// <inheritdoc/>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_DetallesMatricula_MatriculaId_GrupoId", table: "DetallesMatricula");
            migrationBuilder.AlterColumn<int>(name: "GrupoId", table: "DetallesMatricula", type: "int", nullable: true, oldClrType: typeof(int), oldType: "int");
            migrationBuilder.AddColumn<int>(name: "CursoId", table: "DetallesMatricula", type: "int", nullable: true);
            migrationBuilder.Sql("UPDATE d SET CursoId = g.CursoId FROM DetallesMatricula d INNER JOIN Grupos g ON d.GrupoId = g.Id WHERE d.CursoId IS NULL");
            migrationBuilder.AlterColumn<int>(name: "CursoId", table: "DetallesMatricula", type: "int", nullable: false, oldClrType: typeof(int), oldType: "int", oldNullable: true);
            migrationBuilder.CreateIndex(name: "IX_DetallesMatricula_CursoId", table: "DetallesMatricula", column: "CursoId");
            migrationBuilder.CreateIndex(name: "IX_DetallesMatricula_MatriculaId_CursoId", table: "DetallesMatricula", columns: new[] { "MatriculaId", "CursoId" }, unique: true);
            migrationBuilder.AddForeignKey(name: "FK_DetallesMatricula_Cursos_CursoId", table: "DetallesMatricula", column: "CursoId", principalTable: "Cursos", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc/>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_DetallesMatricula_Cursos_CursoId", table: "DetallesMatricula");
            migrationBuilder.DropIndex(name: "IX_DetallesMatricula_CursoId", table: "DetallesMatricula");
            migrationBuilder.DropIndex(name: "IX_DetallesMatricula_MatriculaId_CursoId", table: "DetallesMatricula");
            migrationBuilder.DropColumn(name: "CursoId", table: "DetallesMatricula");
            migrationBuilder.AlterColumn<int>(name: "GrupoId", table: "DetallesMatricula", type: "int", nullable: false, defaultValue: 0, oldClrType: typeof(int), oldType: "int", oldNullable: true);
            migrationBuilder.CreateIndex(name: "IX_DetallesMatricula_MatriculaId_GrupoId", table: "DetallesMatricula", columns: new[] { "MatriculaId", "GrupoId" }, unique: true);
        }
    }
}
