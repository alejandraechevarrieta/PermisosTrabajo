using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class RenombrarTablasESO : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "AnexoESOCategorias",
                newName: "PermisoESOCategorias");

            migrationBuilder.RenameTable(
                name: "AnexoESOItems",
                newName: "PermisoESOItems");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "PermisoESOCategorias",
                newName: "AnexoESOCategorias");

            migrationBuilder.RenameTable(
                name: "PermisoESOItems",
                newName: "AnexoESOItems");
        }
    }
}
