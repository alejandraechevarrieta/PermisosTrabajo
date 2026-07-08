# 🔄 ANÁLISIS DEL CICLO DE VIDA Y COMPORTAMIENTO DE TareaPlanificada

## 1. Ciclo de Vida

Según el HTML, el ciclo de vida es:

```
┌─────────────────────────────────────────────────────────┐
│ TAREA PLANIFICADA - CICLO DE VIDA                        │
├─────────────────────────────────────────────────────────┤
│                                                          │
│  [Cargada]  →  [Disponible]  →  [Seleccionada]  →  [Asignada a PT]
│   en BD       (sin usar)        (checkbox ✓)      (dentro de un Permiso)
│                                                          │
└─────────────────────────────────────────────────────────┘
```

**Evidencia del HTML:**
- Las tareas existen en la tabla desde el inicio: `<table>` con 6 registros predefinidos
- Hay checkboxes: algunos `checked` (ej: OT-7781), otros sin marcar (ej: OT-7782)
- El KPI muestra: "Tareas planificadas: **12**" vs "Seleccionadas hoy: **4**"
- El texto explica: *"Las tareas seleccionadas alimentan automáticamente el permiso"*

---

## 2. Estados Posibles

Observando el HTML, una TareaPlanificada puede estar en:

| Estado | Indicador en HTML | Significado |
|--------|------------------|-------------|
| **No Seleccionada** | `<input type="checkbox">` (sin checked) | Existe pero no se usa hoy |
| **Seleccionada** | `<input type="checkbox" checked>` | Marcada para incluir en un Permiso |
| **En Permiso de Trabajo** | Referenciada en ATS: `OT-7781 / PT-000124` | Ya está asignada a un PT específico |

**No hay evidencia de otros estados** como "Completada", "Cancelada", "Archivada" en el HTML.

---

## 3. Cuándo puede modificarse

**Según el HTML, NO hay evidencia de que se modifiquen las propiedades de la TareaPlanificada:**

- ❌ No hay botones "Editar" en la fila de la tabla
- ❌ No hay campos de edición inline
- ✅ Solo hay un checkbox para **seleccionar/deseleccionar**
- ✅ Hay búsqueda y filtros, pero son para **consultar**, no para modificar

**Lo único que puede cambiar es su SELECCIÓN (checkbox)**:
```html
<input type="checkbox" checked>  ← Puede estar activado o no
```

El botón "Filtrar seleccionadas" refuerza esto: permite visualizar solo las tareas marcadas, pero no cambiar sus datos originales.

---

## 4. Cuándo deja de poder editarse

**El HTML no lo especifica explícitamente**, pero hay indicios:

1. **Una vez seleccionada, probablemente se bloquea su selección mientras está en un PT activo:**
   - Los datos de la tarea en el Permiso deben ser inmutables (no puedo cambiar la tarea después de haber creado el PT)
   - La referencia `OT-7781 / PT-000124` en el ATS sugiere vinculación permanente

2. **Posible bloqueo de desmarcar:**
   - No hay evidencia visual, pero es lógico que una tarea asignada a un PT no pueda deseleccionarse

---

## 5. Cuándo genera un Permiso de Trabajo

**Según el HTML, el PT se genera cuando:**

El texto en la pestaña de Planificación dice:
> *"Las tareas seleccionadas alimentan automáticamente el permiso"*

Esto implica un flujo tipo:
1. Usuario selecciona tareas (checkboxes ✓)
2. Usuario hace clic en un botón "Crear Permiso" o similar (no visible en HTML actual)
3. Se genera un **PT único** que contiene todas las tareas seleccionadas

**No hay botón explícito en el HTML**, pero la redacción "alimentan automáticamente" sugiere que hay una acción que dispara la creación.

---

## 6. ¿Puede una TareaPlanificada generar más de un Permiso de Trabajo?

**NO, según el HTML:**

- En la pestaña de ATS: `Orden / Permiso de trabajo N°: OT-7781 / PT-000124`
- Esto es una **relación 1:1 entre OT (código de tarea) y PT (número de permiso)**
- Una tarea aparece con UN solo PT

**Pero hay una posibilidad no explícita:**
- ¿Podría la misma tarea planificada usarse en múltiples días?
- El HTML no lo menciona, así que debo asumir que **una TareaPlanificada de hoy no se reutiliza mañana**
- Si se repite una tarea, sería un nuevo registro con el mismo código pero fecha diferente

---

## 7. ¿Pueden varias TareasPlanificadas pertenecer al mismo Permiso de Trabajo?

**SÍ, definitivamente. Evidencia sólida:**

1. **KPI de Planificación:**
```
Tareas planificadas: 12
   Seleccionadas hoy: 4
```
   Las 4 seleccionadas van probablemente al **MISMO PT** de ese día

2. **En el Permiso de Trabajo:**
```html
<td class="gray block">Mantenimiento sobre tablero, consignación, verificación operativa, adecuación del frente y liberación controlada.</td>
```
   Este texto parece ser la **combinación/resumen de múltiples tareas**, no una sola tarea
   - Compara con TareaPlanificada: *"Mantenimiento de tablero y bloqueo de energía"*
   - El PT dice "Mantenimiento sobre tablero, **consignación, verificación operativa**, adecuación del frente y **liberación controlada**" (más comprehensivo)

3. **Sección de Responsabilidades:**
   - El PT tiene un campo para "Autorizante", "Ejecutante", "Supervisor"
   - Estos roles aplican a **TODAS las tareas** dentro del PT, no a una individual

**Conclusión:** Múltiples TareasPlanificadas → **1 Permiso de Trabajo** (agrupadas por día/obra/equipo)

---

## 8. Qué información pertenece realmente a TareaPlanificada vs Permiso

### TAREA PLANIFICADA (datos de origen)

| Campo | Evidencia HTML |
|-------|-----------------|
| **Código (OT)** | `<td>OT-7781</td>` - Identificador único de la tarea |
| **Descripción de tarea** | `<td>Mantenimiento de tablero y bloqueo de energía</td>` - Qué se va a hacer |
| **Sector** | `<td>Patio Norte</td>` - Dónde se ejecutará |
| **Contratista** | `<td>Contratista Ejemplo S.A.</td>` - Quién ejecuta |
| **Riesgo principal** | `<td>Bloqueo / Tensión</td>` - Tipo de riesgo dominante |
| **Fecha planificada** | `<td>Hoy 08:00</td>` - Cuándo estaba prevista |

### PERMISO DE TRABAJO (datos derivados/elaborados)

| Campo | Diferencia |
|-------|-----------|
| **Número de PT** | `PT-000124` - Identificador del permiso (creado al agrupar) |
| **Obra** | `ET Luján de Cuyo` - Se hereda de la(s) tarea(s), pero el PT la referencia |
| **Supervisor** | `Supervisor Operativo` - Asignado en el PT, NO viene de la tarea |
| **Lugar de Trabajo** | `Patio Norte` - Puede ser igual al Sector de la tarea, pero el PT lo confirma |
| **Actividad a desarrollar** | `Mantenimiento sobre tablero, consignación, verificación operativa...` - **RESUMEN/COMBINACIÓN de múltiples tareas** |
| **Número de Licencia** | `LIC-2026-0187` - Generado para el PT, no para cada tarea |
| **¿Existe procedimiento?** | Checkbox en el PT - Evaluación en el momento del permiso |
| **¿Anexo ATS?** | Checkbox en el PT - Decisión al crear el PT |
| **Breve descripción** | `Se realizarán tareas planificadas del día...` - Narrativa del PT |

---

## 9. Relaciones entre TareaPlanificada y Permiso

```
TareaPlanificada                    PermisoDeTrabajo
┌──────────────────┐                ┌─────────────────┐
│ OT-7781          │─────┐         │ PT-000124       │
│ Mantenimiento TB │     │         │ Obra: ET Luján  │
│ Sector: P.Norte  │     ├────────→│ Supervisor: ... │
│ Contratista: CA  │     │         │ Lugar: P.Norte  │
│ Riesgo: Bloqueo  │     │         │                 │
│ Planificada: 8am │     │         │                 │
└──────────────────┘     │         └─────────────────┘
						 │
OT-7782                  │         El PT agrupa todas
Inspección Estructura    ├────────→ las tareas
...                      │         seleccionadas
						 │
OT-7783                  │         y crea un contexto
Revisión de Aparejos     ├────────→ unificado
...                      │
						 │
OT-7785                  │
Cateo Previo             ┘
...
```

---

## CONCLUSIONES (Comportamiento Funcional)

1. ✅ **Una TareaPlanificada es inmutable** en sus datos originales
2. ✅ **Solo se puede seleccionar/deseleccionar** (no editar propiedades)
3. ✅ **Una TareaPlanificada → máximo 1 Permiso de Trabajo** (de ese día)
4. ✅ **Múltiples TareasPlanificadas → 1 Permiso de Trabajo** (agrupadas)
5. ✅ **El Permiso es el "contenedor operativo"** que agrupa tareas del mismo día/equipo
6. ✅ **Los datos de la Tarea son de "planificación"**, los del Permiso son de "ejecución/coordinación"
