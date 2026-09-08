using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAutomatismosAnexoI : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Se agrega la categoría "Automatismos a deshabilitar" dentro del grupo "Anexo I - Bloqueo y
            // Etiquetado de Energías" (Id 2), que ya existe. Se usa SCOPE_IDENTITY() para no depender del
            // Id explícito de ese grupo ni de cuántas categorías/ítems se hayan agregado desde entonces.
            migrationBuilder.Sql(@"
                DECLARE @grupoId INT;
                DECLARE @categoriaId INT;

                SELECT @grupoId = Id FROM GralChecklistGrupo WHERE Nombre = N'Anexo I - Bloqueo y Etiquetado de Energías';

                INSERT INTO GralChecklistCategoria (GrupoId, Nombre, Icono, Orden) VALUES (@grupoId, N'Automatismos a deshabilitar', NULL, 2);
                SET @categoriaId = SCOPE_IDENTITY();

                INSERT INTO GralChecklistItem (CategoriaId, Descripcion, Orden) VALUES
                    (@categoriaId, N'DAG Luján de Cuyo-Cacheuta', 1),
                    (@categoriaId, N'DAG SUR', 2),
                    (@categoriaId, N'DAG Interna Nihuil', 3),
                    (@categoriaId, N'DAD Cruz de Piedra', 4),
                    (@categoriaId, N'DAD San Juan', 5),
                    (@categoriaId, N'PRB Cruz de Piedra', 6),
                    (@categoriaId, N'PRB San Juan', 7),
                    (@categoriaId, N'ISLA YPF Luján de Cuyo', 8);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE i FROM GralChecklistItem i
                INNER JOIN GralChecklistCategoria c ON c.Id = i.CategoriaId
                WHERE c.Nombre = N'Automatismos a deshabilitar';

                DELETE FROM GralChecklistCategoria WHERE Nombre = N'Automatismos a deshabilitar';
            ");
        }
    }
}
