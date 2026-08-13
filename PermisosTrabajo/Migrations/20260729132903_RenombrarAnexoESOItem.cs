using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class RenombrarAnexoESOItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnexoESOItem_AnexoESOCategorias_CategoriaEsoId",
                table: "AnexoESOItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AnexoESOItem",
                table: "AnexoESOItem");

            migrationBuilder.DropIndex(
                name: "IX_AnexoESOItem_CategoriaEsoId",
                table: "AnexoESOItem");

            migrationBuilder.RenameTable(
                name: "AnexoESOItem",
                newName: "AnexoESOItems");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AnexoESOItems",
                table: "AnexoESOItems",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AnexoESOItem_CategoriaEsoId",
                table: "AnexoESOItems",
                column: "CategoriaEsoId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnexoESOItem_AnexoESOCategorias_CategoriaEsoId",
                table: "AnexoESOItems",
                column: "CategoriaEsoId",
                principalTable: "AnexoESOCategorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AnexoESOItems",
                table: "AnexoESOItems");

            migrationBuilder.RenameTable(
                name: "AnexoESOItems",
                newName: "AnexoESOItem");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AnexoESOItem",
                table: "AnexoESOItem",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AnexoESOItem_CategoriaEsoId",
                table: "AnexoESOItem",
                column: "CategoriaEsoId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnexoESOItem_AnexoESOCategorias_CategoriaEsoId",
                table: "AnexoESOItem",
                column: "CategoriaEsoId",
                principalTable: "AnexoESOCategorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
