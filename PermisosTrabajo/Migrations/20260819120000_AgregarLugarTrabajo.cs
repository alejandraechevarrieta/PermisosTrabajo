using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class AgregarLugarTrabajo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LugaresTrabajo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LugaresTrabajo", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "LugaresTrabajo",
                columns: new[] { "Id", "Nombre", "Activo" },
                values: new object[,]
                {
                    { 1, "Lugar 1", true },
                    { 2, "Lugar 2", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LugaresTrabajo");
        }
    }
}
