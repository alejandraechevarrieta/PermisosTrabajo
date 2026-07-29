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

            migrationBuilder.CreateTable(
                name: "AnexoESOCategorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnexoESOCategorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnexoESOItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoriaEsoId = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnexoESOItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnexoESOItem_AnexoESOCategorias_CategoriaEsoId",
                        column: x => x.CategoriaEsoId,
                        principalTable: "AnexoESOCategorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnexoESOItem_CategoriaEsoId",
                table: "AnexoESOItem",
                column: "CategoriaEsoId");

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

            // Insertar datos iniciales de categorías ESO
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT AnexoESOCategorias ON;
                INSERT INTO AnexoESOCategorias (Id, Nombre, Icono, Orden) VALUES 
                (1, N'Bloqueo y Etiquetado', N'🔒', 1),
                (2, N'Trabajo en Altura', N'🧗', 2),
                (3, N'Trabajos con Tensión', N'⚡', 3),
                (4, N'Izaje', N'🏗️', 4),
                (5, N'Espacio Confinado', N'🧯', 5),
                (6, N'Excavaciones', N'👷', 6);
                SET IDENTITY_INSERT AnexoESOCategorias OFF;
            ");

            // Insertar datos iniciales de ítems ESO
            migrationBuilder.Sql(@"
                SET IDENTITY_INSERT AnexoESOItem ON;
                INSERT INTO AnexoESOItem (Id, CategoriaEsoId, Descripcion, Orden) VALUES 
                (1, 1, N'¿Se identificaron todas las fuentes de energía?', 1),
                (2, 1, N'¿El personal es idóneo para realizar la consignación?', 2),
                (3, 1, N'¿Se le informó a todos los involucrados?', 3),
                (4, 1, N'¿Se cumplen las 5 reglas de oro?', 4),
                (5, 1, N'¿Se necesita colocar bloqueos secundarios?', 5),
                (6, 1, N'¿Aplica el RUTE?', 6),
                (7, 1, N'Otro', 7),
                (8, 2, N'¿El trabajo en altura es igual o superior a 2 m?', 1),
                (9, 2, N'¿El andamio está inspeccionado y habilitado?', 2),
                (10, 2, N'¿Arnés y cabos de vida en buen estado?', 3),
                (11, 2, N'¿El salva caída retráctil funciona correctamente?', 4),
                (12, 2, N'¿Se midió velocidad del viento?', 5),
                (13, 2, N'¿Plataformas/barquillas inspeccionadas?', 6),
                (14, 2, N'Otro', 7),
                (15, 3, N'Las herramientas fueron verificadas', 1),
                (16, 3, N'Herramientas acordes al nivel de tensión', 2),
                (17, 3, N'Certificación vigente', 3),
                (18, 3, N'Operarios con habilitación', 4),
                (19, 3, N'Equipos aislados', 5),
                (20, 3, N'Plan y rol de rescate', 6),
                (21, 3, N'Otro', 7),
                (22, 4, N'¿La tarea de izaje supera 4000 kg?', 1),
                (23, 4, N'¿Equipo de izado inspeccionado?', 2),
                (24, 4, N'¿Se requiere plan de izaje?', 3),
                (25, 4, N'¿Elementos inspeccionados?', 4),
                (26, 4, N'¿Se requiere señalero / eslingador?', 5),
                (27, 4, N'¿Se midió velocidad del viento?', 6),
                (28, 4, N'Otro', 7),
                (29, 5, N'¿Se requiere medición de gases?', 1),
                (30, 5, N'¿Pueden existir mezclas explosivas?', 2),
                (31, 5, N'¿Se requiere kit de rescate?', 3),
                (32, 5, N'¿Ventilación forzada permanente?', 4),
                (33, 5, N'¿Iluminación antillama?', 5),
                (34, 5, N'¿Medios de acceso/descenso adecuados?', 6),
                (35, 5, N'Otro', 7),
                (36, 6, N'¿La excavación supera 1,2 m?', 1),
                (37, 6, N'¿Existen planos de interferencias?', 2),
                (38, 6, N'¿Se realizaron cateos previos?', 3),
                (39, 6, N'¿Se realizó estudio geo radar?', 4),
                (40, 6, N'¿Se requiere señalización?', 5),
                (41, 6, N'¿Se requiere vigía y arnés?', 6),
                (42, 6, N'Otro', 7);
                SET IDENTITY_INSERT AnexoESOItem OFF;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM AnexoESOItem WHERE Id >= 1 AND Id <= 42");
            migrationBuilder.Sql("DELETE FROM AnexoESOCategorias WHERE Id >= 1 AND Id <= 6");

            migrationBuilder.DropTable(
                name: "AnexoESOItem");

            migrationBuilder.DropTable(
                name: "AnexoESOCategorias");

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
