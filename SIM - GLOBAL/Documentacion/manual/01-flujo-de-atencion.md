<!-- seccion: INICIO | orden: 20 -->
# Flujo de atención de un paciente

Este es el recorrido normal de un paciente en el SIM, de la cita a la factura. Cada paso enlaza a su capítulo.

| Paso | Quién | Dónde | Resultado |
|---|---|---|---|
| 1. Registrar o actualizar al paciente | Recepción | [Pacientes](cap:30-pacientes) | Datos completos y correctos del paciente |
| 2. Asignar la cita (opcional) | Recepción | [Agenda](cap:13-agenda) | Cita en la agenda del especialista |
| 3. Crear la orden de atención | Recepción | [Órdenes de atención](cap:10-ordenes) | Orden con contrato, médico y estudios a realizar |
| 4. Atender | Médico | [Historia clínica](cap:20-historia-clinica), [Endoscopia](cap:21-endoscopia), [Otros estudios](cap:23-otros-estudios) | Historia o informe del estudio |
| 5. Capturar imágenes o video | Médico / auxiliar | [Imágenes y video](cap:22-imagenes-video) | Fotos y video del procedimiento |
| 6. Registro de anestesia | Anestesiólogo | [Registro de anestesia](cap:24-anestesia) | Registro firmado |
| 7. Firmar | Médico | En la misma pantalla de atención | La atención queda cerrada y no se puede modificar |
| 8. Envío a MinSalud | Automático | [Historial RDA](cap:54-historial-rda) | Resumen Digital de Atención enviado |
| 9. Auditar y facturar | Facturación | [Auditoría de órdenes](cap:12-auditoria-ordenes), [Facturación](cap:40-facturacion) | Factura y RIPS |

## Estados de una orden

| Estado | Significado |
|---|---|
| **PENDIENTE** | Creada, aún no atendida. Es el único estado en que la orden se puede editar |
| **ATENDIDO** | Todos sus estudios o consultas fueron atendidos y firmados |
| **CANCELADA** | Anulada; no se atiende ni se factura |

> Antes de firmar revise bien la información: una historia o un estudio firmado **no se puede modificar** (Resolución 3100). Las correcciones se hacen por los mecanismos de auditoría descritos en [Auditoría](cap:52-auditoria).
