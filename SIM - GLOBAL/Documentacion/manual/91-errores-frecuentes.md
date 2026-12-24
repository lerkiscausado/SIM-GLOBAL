<!-- seccion: AYUDA | orden: 91 -->
# Errores frecuentes y qué hacer

## Envío a MinSalud (Historial RDA)

| Mensaje o causa | Qué significa | Qué hacer |
|---|---|---|
| **MPI-001** · "No se encuentra a dicho paciente…" | MinSalud no encuentra al paciente con ese tipo y número de documento | Verifique el documento con el paciente, corríjalo en [Pacientes](cap:30-pacientes) o [Auditoría](cap:52-auditoria) y pulse **Reenviar** |
| "El sexo biológico… no coincide" | El sexo registrado es distinto al de la Registraduría | Corrija el sexo del paciente y reenvíe |
| "…has incorrect display…" | La descripción del diagnóstico no es el texto oficial CIE-10 | El SIM la corrige y reintenta solo. Si vuelve a fallar, avise a soporte |
| Título de un capítulo CIE-10 (K580, K85X, M45X) | Error de la plataforma de MinSalud | No reenvíe; está reportado a MinSalud |
| CUPS no reconocido (error 6007) | MinSalud aún no acepta ese procedimiento | No reenvíe; se reenviará cuando MinSalud lo habilite |
| **403** · "No tienes acceso a esta operación…" | MinSalud no ha habilitado la producción para la institución | Avise al administrador (ver [Interoperabilidad](cap:53-interoperabilidad)) |
| "No fue posible obtener un token…" | Credenciales vencidas o incorrectas | Avise al administrador |
| "Sin configuración de interoperabilidad RDA" | No se pudo leer la configuración (problema pasajero de conexión) | Pulse **Reenviar**. Si se repite, avise a soporte |
| **MPI-005** · "…el servicio EVOL está indisponible…" | Un servicio de MinSalud que valida pacientes nuevos estaba caído | Es pasajero: pulse **Reenviar** más tarde |
| "Excepción consultando el MPI: Se canceló una tarea" | MinSalud tardó demasiado en responder | Es pasajero: revise el resultado del envío y, si falló, pulse **Reenviar** más tarde |
| Atenciones en MinSalud: "Solo los profesionales de la salud pueden consultar" | El usuario en sesión no tiene especialista con número de documento | Complete el documento del especialista en [Talento Humano](cap:31-talento-humano) |
| Atenciones en MinSalud: "MinSalud no autorizó la consulta (HTTP 401/403)" | La consulta de RDA no está habilitada para la institución en ese ambiente | Avise al administrador |
| Atenciones en MinSalud: "MinSalud tardó más de 60 segundos…" | El servicio de MinSalud está lento | Pulse **Consultar de nuevo** más tarde |
| Nota aclaratoria **Pendiente** | El RDA de esa atención aún no ha sido aceptado por MinSalud | Resuelva primero el error del RDA de la atención; al aceptarse, la nota se envía sola |
| Nota aclaratoria con error al consultar el RDA ($document) | MinSalud no devolvió el RDA de la atención | Pulse **Reenviar** más tarde. Si se repite, avise a soporte con la respuesta técnica |

## Generales

| Mensaje | Qué hacer |
|---|---|
| "Esta Ventana se encuentra abierta" | La pantalla ya está abierta: búsquela en **Cambiar ventana** |
| Error de conexión a la base de datos al abrir el SIM | Revise la red y que el servidor esté encendido. En [Soporte técnico](cap:92-soporte-tecnico) › **Ejecutar diagnóstico** puede comprobar la conexión |
| "Se ha perdido la conexión al intentar guardar…" | Revise la red y vuelva a guardar |
| "La orden está ocupada por otro usuario" | Otra persona la tiene abierta; espere o pídale que la cierre |
| "No encontró ninguna webcam" | Ver [Imágenes y video](cap:22-imagenes-video) |
| "Excepción no controlada…" | Tome una captura de pantalla con el mensaje completo (botón **Detalles**) y envíela a soporte |
