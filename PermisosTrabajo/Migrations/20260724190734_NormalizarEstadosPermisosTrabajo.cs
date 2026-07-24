using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class NormalizarEstadosPermisosTrabajo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estado",
                table: "PermisosTrabajo");

            migrationBuilder.AddColumn<int>(
                name: "EstadoId",
                table: "PermisosTrabajo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PermisosTrabajoEstados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermisosTrabajoEstados", x => x.Id);
                });

            // Insertar datos iniciales de estados
            migrationBuilder.InsertData(
                table: "PermisosTrabajoEstados",
                columns: new[] { "Id", "Nombre", "Activo" },
                values: new object[,]
                {
                    { 1, "Borrador", true },
                    { 2, "En ejecución", true },
                    { 3, "Cerrado", true },
                    { 4, "Observación", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PermisosTrabajoEstados");

            migrationBuilder.DropColumn(
                name: "EstadoId",
                table: "PermisosTrabajo");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "PermisosTrabajo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
