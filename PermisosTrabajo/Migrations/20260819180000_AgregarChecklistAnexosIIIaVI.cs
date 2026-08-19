using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PermisosTrabajo.Migrations
{
    /// <inheritdoc />
    public partial class AgregarChecklistAnexosIIIaVI : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // No se hardcodean los Id: se usan SCOPE_IDENTITY() para encadenar Grupo -> Categoria -> Item,
            // así no hay riesgo de colisionar con los Id auto-generados de ESO en la migración anterior.

            migrationBuilder.Sql(@"
                DECLARE @grupoId INT;
                DECLARE @categoriaId INT;

                -- Anexo III - Izaje
                INSERT INTO GralChecklistGrupo (Nombre, Orden) VALUES (N'Anexo III - Izaje', 4);
                SET @grupoId = SCOPE_IDENTITY();
                INSERT INTO GralChecklistCategoria (GrupoId, Nombre, Icono, Orden) VALUES (@grupoId, N'IZAJE', NULL, 1);
                SET @categoriaId = SCOPE_IDENTITY();
                INSERT INTO GralChecklistItem (CategoriaId, Descripcion, Orden) VALUES
                    (@categoriaId, N'Se cuenta con plan de izaje carga superior 4000 kg.', 1),
                    (@categoriaId, N'Condiciones climáticas seguras para la operación.', 2),
                    (@categoriaId, N'Se realizó control del equipo con evidencia.', 3),
                    (@categoriaId, N'Personal mínimo disponible: operador, señalero, eslingador.', 4),
                    (@categoriaId, N'Zona de maniobra libre de obstáculos y señalizada.', 5),
                    (@categoriaId, N'Zona libre de interferencias eléctricas.', 6),
                    (@categoriaId, N'ATS presente y conocido por involucrados.', 7),
                    (@categoriaId, N'Certificaciones disponibles en sitio.', 8),
                    (@categoriaId, N'Tabla y capacidad de carga visible.', 9),
                    (@categoriaId, N'Estabilizadores extendidos y con apoyo.', 10),
                    (@categoriaId, N'Prueba de funcionamiento realizada.', 11);
            ");

            migrationBuilder.Sql(@"
                DECLARE @grupoId INT;
                DECLARE @categoriaId INT;

                -- Anexo IV - Trabajos con Tensión
                INSERT INTO GralChecklistGrupo (Nombre, Orden) VALUES (N'Anexo IV - Trabajos con Tensión', 5);
                SET @grupoId = SCOPE_IDENTITY();
                INSERT INTO GralChecklistCategoria (GrupoId, Nombre, Icono, Orden) VALUES (@grupoId, N'Medidas Preventivas', NULL, 1);
                SET @categoriaId = SCOPE_IDENTITY();
                INSERT INTO GralChecklistItem (CategoriaId, Descripcion, Orden) VALUES
                    (@categoriaId, N'Se realizó ATS.', 1),
                    (@categoriaId, N'ATS presente en el lugar.', 2),
                    (@categoriaId, N'Condiciones atmosféricas permiten TcT.', 3),
                    (@categoriaId, N'Distancias seguras conocidas.', 4),
                    (@categoriaId, N'Área delimitada y carteles colocados.', 5),
                    (@categoriaId, N'Procedimiento y equipo de rescate disponible.', 6),
                    (@categoriaId, N'Inspección visual realizada.', 7),
                    (@categoriaId, N'EPP adecuados y controlados.', 8),
                    (@categoriaId, N'Herramientas certificadas.', 9),
                    (@categoriaId, N'Casco, calzado, protección ocular/facial.', 10),
                    (@categoriaId, N'Mangas/guantes dieléctricos.', 11),
                    (@categoriaId, N'Arnés y comunicación.', 12);
            ");

            migrationBuilder.Sql(@"
                DECLARE @grupoId INT;
                DECLARE @categoriaId INT;

                -- Anexo V - Excavaciones
                INSERT INTO GralChecklistGrupo (Nombre, Orden) VALUES (N'Anexo V - Excavaciones', 6);
                SET @grupoId = SCOPE_IDENTITY();
                INSERT INTO GralChecklistCategoria (GrupoId, Nombre, Icono, Orden) VALUES (@grupoId, N'EXCAVACIONES', NULL, 1);
                SET @categoriaId = SCOPE_IDENTITY();
                INSERT INTO GralChecklistItem (CategoriaId, Descripcion, Orden) VALUES
                    (@categoriaId, N'Las condiciones del terreno se evaluaron antes de iniciar las tareas.', 1),
                    (@categoriaId, N'Se recomienda realizar cateos previos.', 2),
                    (@categoriaId, N'Se verificaron interferencias de la zona.', 3),
                    (@categoriaId, N'Se proporcionan accesos y egresos seguros.', 4),
                    (@categoriaId, N'Escaleras superan 1 m del borde y están fijadas.', 5),
                    (@categoriaId, N'Excavación iluminada.', 6),
                    (@categoriaId, N'Zona señalizada.', 7),
                    (@categoriaId, N'Método mecánico.', 8),
                    (@categoriaId, N'Método manual.', 9),
                    (@categoriaId, N'Acopio a mínimo 2 m del borde.', 10),
                    (@categoriaId, N'Topes de seguridad colocados.', 11),
                    (@categoriaId, N'Trabajadores a 1,80 m con arnés y soga guía.', 12),
                    (@categoriaId, N'Zona de circulación de equipos definida.', 13),
                    (@categoriaId, N'Procedimiento de rescate disponible.', 14),
                    (@categoriaId, N'Personal capacitado.', 15),
                    (@categoriaId, N'Personal vigía.', 16),
                    (@categoriaId, N'Se requiere entibamiento de zanja.', 17),
                    (@categoriaId, N'Taludes conforme norma o diseño.', 18),
                    (@categoriaId, N'Se requieren rampas de acceso.', 19);
            ");

            migrationBuilder.Sql(@"
                DECLARE @grupoId INT;
                DECLARE @categoriaId INT;

                -- Anexo VI - Espacios Confinados
                INSERT INTO GralChecklistGrupo (Nombre, Orden) VALUES (N'Anexo VI - Espacios Confinados', 7);
                SET @grupoId = SCOPE_IDENTITY();
                INSERT INTO GralChecklistCategoria (GrupoId, Nombre, Icono, Orden) VALUES (@grupoId, N'ESPACIOS CONFINADOS', NULL, 1);
                SET @categoriaId = SCOPE_IDENTITY();
                INSERT INTO GralChecklistItem (CategoriaId, Descripcion, Orden) VALUES
                    (@categoriaId, N'Condiciones del terreno evaluadas.', 1),
                    (@categoriaId, N'Personal con aptitud física requerida.', 2),
                    (@categoriaId, N'Se comunicó el inicio a involucrados.', 3),
                    (@categoriaId, N'Inspección previa del sector.', 4),
                    (@categoriaId, N'Medición de atmósfera explosiva requerida.', 5),
                    (@categoriaId, N'Existe deficiencia de oxígeno.', 6),
                    (@categoriaId, N'Ventilación forzada requerida.', 7),
                    (@categoriaId, N'Ventilación natural.', 8),
                    (@categoriaId, N'Libre de sustancias inflamables o tóxicas.', 9),
                    (@categoriaId, N'Conexiones inspeccionadas por posibles fugas.', 10),
                    (@categoriaId, N'Comunicación permanente.', 11),
                    (@categoriaId, N'Se requiere vigía.', 12),
                    (@categoriaId, N'Equipos y herramientas inspeccionados.', 13),
                    (@categoriaId, N'EPP en condiciones.', 14),
                    (@categoriaId, N'Riesgos eléctricos controlados.', 15),
                    (@categoriaId, N'Extintor disponible.', 16),
                    (@categoriaId, N'Fichas de seguridad disponibles.', 17),
                    (@categoriaId, N'Equipo de respiración autónoma requerido.', 18),
                    (@categoriaId, N'Señalización correspondiente.', 19),
                    (@categoriaId, N'Procedimiento de rescate.', 20),
                    (@categoriaId, N'Equipo de rescate acorde.', 21);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE i FROM GralChecklistItem i
                INNER JOIN GralChecklistCategoria c ON c.Id = i.CategoriaId
                INNER JOIN GralChecklistGrupo g ON g.Id = c.GrupoId
                WHERE g.Nombre IN (N'Anexo III - Izaje', N'Anexo IV - Trabajos con Tensión', N'Anexo V - Excavaciones', N'Anexo VI - Espacios Confinados');

                DELETE c FROM GralChecklistCategoria c
                INNER JOIN GralChecklistGrupo g ON g.Id = c.GrupoId
                WHERE g.Nombre IN (N'Anexo III - Izaje', N'Anexo IV - Trabajos con Tensión', N'Anexo V - Excavaciones', N'Anexo VI - Espacios Confinados');

                DELETE FROM GralChecklistGrupo
                WHERE Nombre IN (N'Anexo III - Izaje', N'Anexo IV - Trabajos con Tensión', N'Anexo V - Excavaciones', N'Anexo VI - Espacios Confinados');
            ");
        }
    }
}
