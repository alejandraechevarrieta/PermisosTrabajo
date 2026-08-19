using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class UnificarChecklist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GralChecklistGrupo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GralChecklistGrupo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GralChecklistCategoria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GrupoId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GralChecklistCategoria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GralChecklistCategoria_GralChecklistGrupo_GrupoId",
                        column: x => x.GrupoId,
                        principalTable: "GralChecklistGrupo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GralChecklistItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GralChecklistItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GralChecklistItem_GralChecklistCategoria_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "GralChecklistCategoria",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PermisoChecklistRespuesta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermisoTrabajoId = table.Column<int>(type: "int", nullable: false),
                    ChecklistItemId = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermisoChecklistRespuesta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PermisoChecklistRespuesta_PermisosTrabajo_PermisoTrabajoId",
                        column: x => x.PermisoTrabajoId,
                        principalTable: "PermisosTrabajo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PermisoChecklistRespuesta_GralChecklistItem_ChecklistItemId",
                        column: x => x.ChecklistItemId,
                        principalTable: "GralChecklistItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GralChecklistCategoria_GrupoId",
                table: "GralChecklistCategoria",
                column: "GrupoId");

            migrationBuilder.CreateIndex(
                name: "IX_GralChecklistItem_CategoriaId",
                table: "GralChecklistItem",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_PermisoChecklistRespuesta_PermisoTrabajoId",
                table: "PermisoChecklistRespuesta",
                column: "PermisoTrabajoId");

            migrationBuilder.CreateIndex(
                name: "IX_PermisoChecklistRespuesta_ChecklistItemId",
                table: "PermisoChecklistRespuesta",
                column: "ChecklistItemId");

            // Grupos de checklist
            migrationBuilder.InsertData(
                table: "GralChecklistGrupo",
                columns: new[] { "Id", "Nombre", "Orden" },
                values: new object[,]
                {
                    { 1, "ESO", 1 },
                    { 2, "Anexo I - Bloqueo y Etiquetado de Energías", 2 },
                    { 3, "Anexo II - Trabajo en Altura", 3 }
                });

            // Categorías de Anexo I y Anexo II (las de ESO se migran desde las tablas existentes más abajo)
            migrationBuilder.InsertData(
                table: "GralChecklistCategoria",
                columns: new[] { "Id", "GrupoId", "Nombre", "Icono", "Orden" },
                values: new object[,]
                {
                    { 4, 2, "Condiciones de entrega de equipos", null, 1 },
                    { 5, 3, "Trabajo en Altura", null, 1 },
                    { 6, 3, "Andamios", null, 2 },
                    { 7, 3, "Plataforma de Trabajo", null, 3 }
                });

            // Ítems de Anexo I (Condiciones de entrega de equipos)
            migrationBuilder.InsertData(
                table: "GralChecklistItem",
                columns: new[] { "Id", "CategoriaId", "Descripcion", "Orden" },
                values: new object[,]
                {
                    { 1, 4, "Corte Visible", 1 },
                    { 2, 4, "Tarjeta de Peligro NO OPERAR", 2 },
                    { 3, 4, "Recierre anulados", 3 },
                    { 4, 4, "Bloqueo eléctrico y mecánico", 4 },
                    { 5, 4, "Puestas a tierra", 5 },
                    { 6, 4, "Anulación C. Continua", 6 },
                    { 7, 4, "Identificación zona PELIGRO", 7 },
                    { 8, 4, "Identificación zona TRABAJO", 8 },
                    { 9, 4, "Anulación C. Alterna", 9 }
                });

            // Ítems de Anexo II - Trabajo en Altura
            migrationBuilder.InsertData(
                table: "GralChecklistItem",
                columns: new[] { "Id", "CategoriaId", "Descripcion", "Orden" },
                values: new object[,]
                {
                    { 10, 5, "La supervisión permanecerá durante los trabajos.", 1 },
                    { 11, 5, "El equipamiento para rescate se encuentra en el lugar.", 2 },
                    { 12, 5, "Está limitado el acceso de personas al área de trabajo.", 3 },
                    { 13, 5, "Se controló el arnés anti caídas.", 4 },
                    { 14, 5, "El personal involucrado conoce los riesgos y medidas de control.", 5 },
                    { 15, 5, "Los factores meteorológicos permiten realizar el trabajo.", 6 }
                });

            // Ítems de Anexo II - Andamios
            migrationBuilder.InsertData(
                table: "GralChecklistItem",
                columns: new[] { "Id", "CategoriaId", "Descripcion", "Orden" },
                values: new object[,]
                {
                    { 16, 6, "Los andamios son estables.", 1 },
                    { 17, 6, "El andamio está asegurado correctamente.", 2 },
                    { 18, 6, "Los andamios están nivelados.", 3 },
                    { 19, 6, "Todos los trabajadores poseen arnés.", 4 },
                    { 20, 6, "Se revisó la rigidez y estabilidad de los andamios.", 5 },
                    { 21, 6, "El personal ha recibido instrucción específica.", 6 },
                    { 22, 6, "Los trabajadores están entrenados en armado de andamios.", 7 },
                    { 23, 6, "Se dispone de una caja para colocar herramientas.", 8 },
                    { 24, 6, "Guardapiés y barandales en buen estado.", 9 },
                    { 25, 6, "Existen buenos puntos de anclaje.", 10 },
                    { 26, 6, "Es un andamio rodante.", 11 },
                    { 27, 6, "Se requieren redes de seguridad.", 12 }
                });

            // Ítems de Anexo II - Plataforma de Trabajo
            migrationBuilder.InsertData(
                table: "GralChecklistItem",
                columns: new[] { "Id", "CategoriaId", "Descripcion", "Orden" },
                values: new object[,]
                {
                    { 28, 7, "Cuenta con certificación vigente.", 1 },
                    { 29, 7, "Canasta o barquilla en buen estado.", 2 },
                    { 30, 7, "Pluma extensible en buen estado.", 3 },
                    { 31, 7, "Posee alarma de sonido.", 4 },
                    { 32, 7, "Bomba eléctrica y sistema de bajada de emergencia.", 5 },
                    { 33, 7, "Estructura en buen estado.", 6 },
                    { 34, 7, "Puntos de anclaje para arnés.", 7 },
                    { 35, 7, "Doble comandos o mando superior.", 8 },
                    { 36, 7, "Botón parada de emergencia.", 9 },
                    { 37, 7, "Cuenta con PAT.", 10 },
                    { 38, 7, "Posee estabilizadores.", 11 },
                    { 39, 7, "Otra.", 12 }
                });

            // Migrar categorías e ítems existentes de ESO (contenido real desconocido de antemano,
            // por eso se copia con SQL en lugar de hardcodearlo) hacia el esquema genérico.
            migrationBuilder.Sql(
                @"INSERT INTO GralChecklistCategoria (GrupoId, Nombre, Icono, Orden)
                  SELECT 1, Nombre, Icono, Orden FROM PermisoESOCategorias;");

            migrationBuilder.Sql(
                @"INSERT INTO GralChecklistItem (CategoriaId, Descripcion, Orden)
                  SELECT nc.Id, oi.Descripcion, oi.Orden
                  FROM PermisoESOItems oi
                  INNER JOIN PermisoESOCategorias oc ON oc.Id = oi.CategoriaEsoId
                  INNER JOIN GralChecklistCategoria nc ON nc.GrupoId = 1 AND nc.Nombre = oc.Nombre;");

            // Las tablas específicas de ESO y de condiciones de entrega quedan reemplazadas por el esquema genérico
            migrationBuilder.DropTable(
                name: "PermisoESOItems");

            migrationBuilder.DropTable(
                name: "PermisoESOCategorias");

            migrationBuilder.DropTable(
                name: "GralEquipoCondicionEntrega");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PermisoESOCategorias",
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
                    table.PrimaryKey("PK_PermisoESOCategorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PermisoESOItems",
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
                    table.PrimaryKey("PK_PermisoESOItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PermisoESOItems_PermisoESOCategorias_CategoriaEsoId",
                        column: x => x.CategoriaEsoId,
                        principalTable: "PermisoESOCategorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PermisoESOItems_CategoriaEsoId",
                table: "PermisoESOItems",
                column: "CategoriaEsoId");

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

            migrationBuilder.DropTable(
                name: "PermisoChecklistRespuesta");

            migrationBuilder.DropTable(
                name: "GralChecklistItem");

            migrationBuilder.DropTable(
                name: "GralChecklistCategoria");

            migrationBuilder.DropTable(
                name: "GralChecklistGrupo");
        }
    }
}
