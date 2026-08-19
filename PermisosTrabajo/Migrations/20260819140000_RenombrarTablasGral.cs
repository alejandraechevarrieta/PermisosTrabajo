using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class RenombrarTablasGral : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "Obras",
                newName: "GralObra");

            migrationBuilder.RenameTable(
                name: "Sectores",
                newName: "GralSector");

            migrationBuilder.RenameTable(
                name: "Contratistas",
                newName: "GralContratista");

            migrationBuilder.RenameTable(
                name: "LugaresTrabajo",
                newName: "GralLugarTrabajo");

            migrationBuilder.RenameTable(
                name: "Riesgos",
                newName: "GralRiesgo");

            migrationBuilder.RenameTable(
                name: "Supervisores",
                newName: "GralSupervisor");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "GralObra",
                newName: "Obras");

            migrationBuilder.RenameTable(
                name: "GralSector",
                newName: "Sectores");

            migrationBuilder.RenameTable(
                name: "GralContratista",
                newName: "Contratistas");

            migrationBuilder.RenameTable(
                name: "GralLugarTrabajo",
                newName: "LugaresTrabajo");

            migrationBuilder.RenameTable(
                name: "GralRiesgo",
                newName: "Riesgos");

            migrationBuilder.RenameTable(
                name: "GralSupervisor",
                newName: "Supervisores");
        }
    }
}
