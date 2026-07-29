using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class AgregarColumnasPermisosTrabajo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NLicencia",
                table: "PermisosTrabajo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "ProcedimientoA",
                table: "PermisosTrabajo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ATS",
                table: "PermisosTrabajo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Descripcion",
                table: "PermisosTrabajo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NLicencia",
                table: "PermisosTrabajo");

            migrationBuilder.DropColumn(
                name: "ProcedimientoA",
                table: "PermisosTrabajo");

            migrationBuilder.DropColumn(
                name: "ATS",
                table: "PermisosTrabajo");

            migrationBuilder.DropColumn(
                name: "Descripcion",
                table: "PermisosTrabajo");
        }
    }
}
