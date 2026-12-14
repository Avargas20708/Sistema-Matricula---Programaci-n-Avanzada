using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace ProyectoFinal_VargasAnaCarolina.Data.Migrations
{
    /// <inheritdoc/>
    public partial class AgregarDuracionCarrera : Migration
    {
        /// <inheritdoc/>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(name: "DuracionAnios", table: "Carreras", type: "int", nullable: false, defaultValue: 0);
        }

        /// <inheritdoc/>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "DuracionAnios", table: "Carreras");
        }
    }
}
