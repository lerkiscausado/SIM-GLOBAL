<!-- seccion: ARCHIVO | orden: 20 | pantallas: frmHistoria, frmHistoriaGL, frmNotaAclaratoria -->
# Historia clínica

**Dónde:** Archivo › Estudios › **Historia**.

## Abrir la historia

1. En **Pacientes por Atender** (a la izquierda) aparecen los pacientes con orden pendiente. Pulse **Actualizar Pacientes** para refrescar la lista.
2. Seleccione el paciente y pulse **Nuevo**.
3. En **Historias Anteriores** puede ver las atenciones previas del paciente; seleccione una y pulse **Vista Previa Historias Clínicas** para leerla.

## Estado de la historia

El encabezado azul muestra el estado:

| Estado | Significado |
|---|---|
| ● **Borrador** | Aún no se ha firmado; se puede modificar |
| ● **Firmada** | Firmada; ya no se puede modificar |
| ✔ **Firmada y enviada a MinSalud** | MinSalud recibió el Resumen Digital de Atención (RDA) |
| ✖ **Firmada · error al enviar a MinSalud** | La historia está firmada, pero el RDA fue rechazado: revise el [Historial RDA](cap:54-historial-rda) |

Junto a la casilla **Firmar** aparece **"Falta: motivo, antecedentes, diagnóstico"** (lo que aplique) o **"✔ Lista para firmar"**. Las pestañas con datos pendientes se marcan en rojo.

## Diligenciar

Las pestañas siguen el orden de la consulta:

| Pestaña | Contenido |
|---|---|
| **Motivo de Consulta** | Responsables o acompañantes y descripción del motivo (obligatorio) |
| **Consulta de Control o Evolución** | Para consultas de control |
| **Enfermedad Actual** | Descripción (obligatoria) |
| **Revisión por Sistemas** | Seleccione el sistema, escriba la descripción y pulse **Agregar Revisión por Sistemas** |
| **Antecedentes** | Familiares y personales (obligatorios). Se usan para el RDA del paciente |
| **Examen Físico** | Descripción general, signos vitales (temperatura, F.R., F.C., T.A.), talla, peso e IMC; examen por regiones |
| **Diagnóstico** | Diagnósticos CIE-10 y descripción (ver abajo) |
| **Análisis y Plan a Seguir** | Obligatorio |
| **Remisión** | Si remite al paciente |
| **Órdenes Médicas** | Formulación de medicamentos, laboratorios, estudios diagnósticos y procedimientos, con su impresión |

### Diagnósticos CIE-10

1. Busque el diagnóstico por código o nombre.
2. Agréguelo con el botón **Agregar Diagnósticos**: la **flecha roja hacia abajo** agrega el diagnóstico; la **flecha hacia arriba** lo quita de la lista.
3. Debe haber **al menos un diagnóstico CIE-10** para poder firmar. La historia debe estar guardada antes de agregar diagnósticos, medicamentos o exámenes.

## Guardar y firmar

1. Pulse **Guardar** cuantas veces quiera mientras la historia esté en borrador.
2. Cuando esté completa, marque la casilla **Firmar**, pulse **Guardar** y confirme el mensaje "¿Desea Firmar la Historia? Si continúa no se podrán hacer cambios".
3. El SIM firma la historia, cierra la atención y envía el RDA a MinSalud **en segundo plano**: puede seguir trabajando. En la esquina de la pantalla aparece un aviso con el resultado del envío.
4. El SIM pregunta si desea imprimir la historia.

> **Importante:** una historia firmada **no se puede modificar** (Resolución 3100). Si intenta guardar cambios, el SIM lo impide y deja registro del intento. Para corregir o completar una historia firmada, el médico que la firmó registra una **nota aclaratoria** (ver abajo).

## Notas aclaratorias

Una nota aclaratoria corrige o completa una historia **ya firmada** sin modificarla: la historia original queda igual y la nota se guarda aparte, con la fecha, la hora y el nombre de quien la escribe (Resolución 3100 de 2019).

**Quién puede hacerla:** solo el **médico que firmó la historia**. Si otro usuario lo intenta, el SIM muestra "Solo el médico que firmó la historia puede registrar notas aclaratorias".

**Dónde:**

- En la historia abierta y firmada, botón **Nota aclaratoria** del encabezado azul.
- En **Historias Anteriores**, clic derecho sobre la historia › **Nota aclaratoria de esta historia…**
- En el menú principal, Archivo › Estudios › **Notas aclaratorias**: muestra todas las historias que usted ha firmado.

**Pasos:**

1. Seleccione la historia en la lista de la izquierda (puede buscar por orden, documento o nombre del paciente).
2. Revise las notas que ya tiene, si las hay.
3. Escriba el **Motivo** (puede elegir uno de la lista o escribir otro) y la **Aclaración**.
4. Pulse **Firmar y guardar nota** y confirme. La nota queda firmada a su nombre y **no se puede modificar ni borrar**; si necesita corregirla, registre otra nota.

**Envío a MinSalud:** la nota se envía sola a MinSalud asociada al RDA de esa atención. La columna **MinSalud** de la lista de notas muestra el estado:

| Estado | Qué significa |
|---|---|
| **Enviada** | MinSalud recibió la nota |
| **Pendiente** | El RDA de la atención todavía no ha sido aceptado por MinSalud. La nota se envía sola cuando se acepte |
| **Con error** | MinSalud no la recibió. Seleccione la nota y pulse **Reenviar a MinSalud**, o revise el motivo en [Historial RDA](cap:54-historial-rda) |

> Las notas aclaratorias se aplican a historias clínicas. Los informes de procedimiento (endoscopias) aún no tienen esta opción.

## Mensajes frecuentes

| Mensaje | Qué hacer |
|---|---|
| "Campo … es Obligatorio" | Complete el campo indicado |
| "Diagnóstico CIE10 es obligatorio" | Agregue al menos un diagnóstico |
| "Debe Guardar la historia para agregar …" | Pulse Guardar y luego agregue el ítem |
| "La historia clínica no se pudo firmar. Verifique si fue guardada." | Guarde de nuevo y vuelva a firmar; si persiste, avise a soporte |
