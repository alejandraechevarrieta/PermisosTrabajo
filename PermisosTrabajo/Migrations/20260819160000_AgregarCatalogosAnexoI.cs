using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCatalogosAnexoI : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GralTipoTrabajo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GralTipoTrabajo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GralEquipoEstado",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GralEquipoEstado", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GralEquipoCondicionEntrega",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GralEquipoCondicionEntrega", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "GralTipoTrabajo",
                columns: new[] { "Id", "Nombre", "Activo" },
                values: new object[,]
                {
                    { 1, "Equipos de Potencia", true },
                    { 2, "Equipos Auxiliares", true },
                    { 3, "Con Tensión", true },
                    { 4, "Prueba de Equipos", true }
                });

            migrationBuilder.InsertData(
                table: "GralEquipoEstado",
                columns: new[] { "Id", "Nombre", "Activo" },
                values: new object[,]
                {
                    { 1, "En servicio", true },
                    { 2, "Fuera de servicio", true }
                });

            migrationBuilder.InsertData(
                table: "GralEquipoCondicionEntrega",
                columns: new[] { "Id", "Nombre", "Orden", "Activo" },
                values: new object[,]
                {
                    { 1, "Corte Visible", 1, true },
                    { 2, "Tarjeta de Peligro NO OPERAR", 2, true },
                    { 3, "Recierre anulados", 3, true },
                    { 4, "Bloqueo eléctrico y mecánico", 4, true },
                    { 5, "Puestas a tierra", 5, true },
                    { 6, "Anulación C. Continua", 6, true },
                    { 7, "Identificación zona PELIGRO", 7, true },
                    { 8, "Identificación zona TRABAJO", 8, true },
                    { 9, "Anulación C. Alterna", 9, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GralTipoTrabajo");

            migrationBuilder.DropTable(
                name: "GralEquipoEstado");

            migrationBuilder.DropTable(
                name: "GralEquipoCondicionEntrega");
        }
    }
}
