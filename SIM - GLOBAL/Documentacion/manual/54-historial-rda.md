<!-- seccion: CONFIGURACIÓN | orden: 54 | pantallas: frmHistorialRDA, frmToastRDA -->
# Historial RDA (envíos a MinSalud)

Cada vez que se firma una historia o un estudio, el SIM envía a MinSalud el **Resumen Digital de Atención (RDA)**, según la Resolución 1888 de 2025. Esta pantalla muestra si cada envío llegó bien y qué hacer si no.

**Dónde:** Configuración › Sistema › **Historial RDA**.

## Qué se ve

- **Arriba**, el ambiente en uso: **● PRODUCCIÓN** (envío oficial) o **● PRUEBAS (SANDBOX)**.
- **Cuatro tarjetas**: envíos en el periodo, aceptados por MinSalud, con error por resolver y errores ya corregidos.
- **Filtros**:
  - **Periodo**: hoy, últimos 7 días, últimos 30 días o todo.
  - **Mostrar**: todos, aceptados, con error por resolver o errores ya corregidos.
  - **Buscar**: paciente, documento u orden.
  - **Ambiente**: producción, pruebas o todos. Por defecto, el ambiente en uso. Lo enviado al ambiente de pruebas se conserva solo como soporte.
- **Detalle**: al seleccionar un envío se ven el paciente, la orden, la fecha, el ambiente, el resultado en lenguaje sencillo y **qué hacer**.

Cada atención genera dos envíos: **RDA-Paciente** (antecedentes del paciente) y **RDA-Consulta Externa** (la atención o el procedimiento). Además, cada [nota aclaratoria](cap:20-historia-clinica) de una historia firmada aparece como **Nota aclaratoria**; si tiene error, **Reenviar a MinSalud** vuelve a enviar esa misma nota.

## Botones

| Botón | Para qué |
|---|---|
| **Reenviar a MinSalud** | Vuelve a enviar un envío con error, después de corregir la causa. Solo para errores del ambiente en uso |
| **Copiar código MinSalud** | Copia el identificador que MinSalud asignó a un envío aceptado |
| **Ver respuesta técnica** | Muestra la respuesta completa de MinSalud, para soporte |

## Aviso al firmar

Al firmar, en la esquina de la pantalla aparece un aviso con el resultado del envío. Si dice error, la atención igual quedó firmada; revise el motivo aquí.

Los errores más comunes y su solución están en [Errores frecuentes](cap:91-errores-frecuentes).
