<!-- seccion: ARCHIVO | orden: 10 | pantallas: frmOrdenes -->
# Órdenes de atención (nueva orden)

La orden de atención registra qué se le va a hacer al paciente, con qué contrato y con qué médico. Sin orden no se puede abrir la historia, el estudio ni facturar.

**Dónde:** Archivo › Orden de atención › **Nuevo**.

## Crear una orden

1. En la lista de la izquierda busque y seleccione al **paciente**. Si no existe, pulse **Registro de Usuarios** para crearlo (ver [Pacientes](cap:30-pacientes)). La pestaña **Pacientes Agendados** muestra los pacientes con cita.
2. Pulse **Nuevo**.
3. Diligencie los datos de la orden:

| Campo | Qué poner |
|---|---|
| **Fecha Orden** | Fecha de la orden médica (obligatoria) |
| **Entidad o Contrato** | El contrato con que se atiende (obligatorio). Define la tarifa |
| **Subentidad** | Si el contrato la maneja |
| **Médico** | El especialista que atiende (obligatorio) |
| **Tipo de Estudio** | El tipo de servicio (obligatorio) |
| **Sede** | La sede donde se atiende |
| **Autorización** y **No. de Orden** | Números de autorización y de orden de la entidad, si aplica |
| **Tipo Afiliado / Régimen, Tipo Usuario / Ámbito / Finalidad** | Datos para RIPS |
| **Fecha Entrega** | Fecha estimada de entrega de resultados |

4. En **Seleccione Estudios** elija el procedimiento o consulta y agréguelo con el botón de agregar. El **Valor** sale de la tarifa del contrato; escriba el **Copago** si aplica y revise el **Neto** (no puede ser negativo). Puede agregar varios estudios.
5. Pulse **Guardar**. El SIM puede preguntar si desea **generar un recibo de caja**.

## Editar o cancelar una orden

- Seleccione la orden en la pestaña **Órdenes** y pulse **Editar**. Solo se pueden editar órdenes en estado **PENDIENTE**; una orden atendida o cancelada no se modifica.
- Si otro usuario tiene la orden abierta, el SIM avisa "La orden está ocupada por otro usuario".
- Para anularla, pulse **Cancelar** y confirme. No se puede cancelar una orden ya atendida.
- Una orden no puede quedar sin servicios: para cambiar un estudio, agregue primero el correcto y luego elimine el incorrecto. No se puede eliminar un estudio que ya tiene fotos capturadas o un informe guardado.

## Mensajes frecuentes

| Mensaje | Qué hacer |
|---|---|
| "No ha seleccionado el paciente" | Seleccione el paciente en la lista antes de pulsar Nuevo |
| "Debe Seleccionar el Contrato" / "Debe seleccionar el médico" / "Debe seleccionar el Tipo de Estudio" | Complete esos campos |
| "Falta los servicios a prestar al paciente" | Agregue al menos un estudio |
| "Número de consecutivo ya existe" | Revise el consecutivo del estudio |
| "Solo se puede editar la Orden si está en estado PENDIENTE" | La orden ya fue atendida o cancelada |
