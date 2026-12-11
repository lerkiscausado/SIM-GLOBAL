# Manual de usuario · SIM – Sistema Integrado Médico

**Versión del software:** 6.0.0 (compilación 6.0.2612.1, diciembre de 2026)
**Licencia:** GASTROLAP S.A.S.
**Alcance de este manual:** historia clínica, endoscopia, captura de imágenes y video, y el envío del Resumen Digital de Atención (RDA) a MinSalud. Los demás módulos (facturación, contratación, inventario, etc.) no cambiaron en esta versión y no se describen aquí.

---

## 1. Novedades de la versión 6.0

| Novedad | Qué cambia para el usuario |
|---|---|
| **Interoperabilidad RDA (Res. 1888 de 2025)** | Al firmar una historia o un estudio, el SIM envía automáticamente el resumen de la atención a MinSalud, en segundo plano |
| **Historial RDA** | Pantalla nueva para ver si cada envío llegó bien, por qué falló y reenviarlo |
| **Historia firmada no editable (Res. 3100)** | Una historia firmada ya no se puede modificar; queda registro de quién la creó, modificó y firmó |
| **Historia clínica renovada** | Encabezado con el estado (Borrador, Firmada, enviada a MinSalud) y aviso de lo que falta antes de firmar |
| **Estilo común** | Todas las pantallas tienen la franja azul de encabezado y el mismo estilo |
| **Captura de imágenes más estable** | Si la cámara se desconecta, el SIM ya no se bloquea: avisa una vez y conserva lo grabado |

---

## 2. Ingreso y menú

1. Abra el SIM, escriba su usuario y contraseña, y elija la licencia.
2. El menú superior tiene cuatro pestañas: **ARCHIVO**, **ADMINISTRACIÓN**, **CONTABLE** y **CONFIGURACIÓN**. Cada usuario ve solo las opciones que su perfil tiene habilitadas.

| Necesito… | Dónde está |
|---|---|
| Crear o consultar órdenes, ver la agenda | ARCHIVO › Orden de atención |
| Historia clínica, endoscopia, imágenes, anestesia | ARCHIVO › Estudios |
| Pacientes, empleados, especialistas | ADMINISTRACIÓN |
| Ver los envíos a MinSalud | CONFIGURACIÓN › Sistema › **Historial RDA** |
| Configurar la conexión con MinSalud (solo administrador) | CONFIGURACIÓN › Sistema › **Interoperabilidad** |
| Ver la versión instalada | Botón **Acerca de** |

---

## 3. Historia clínica

### 3.1 Diligenciar la historia

1. Abra **ARCHIVO › Estudios › Historia**.
2. Seleccione el paciente en la lista de la izquierda y pulse **Nuevo**.
3. Diligencie el motivo de consulta, la enfermedad actual, los antecedentes (familiares y personales) y las demás pestañas.
4. Agregue **al menos un diagnóstico CIE-10**:
   - la **flecha roja hacia abajo** agrega el diagnóstico seleccionado;
   - la **flecha hacia arriba** elimina el diagnóstico de la lista.

### 3.2 Saber qué falta

El encabezado azul muestra el estado de la historia:

| Estado | Significado |
|---|---|
| ● **Borrador** | Aún no se ha firmado; se puede modificar |
| ● **Firmada** | Firmada; ya no se puede modificar |
| ✔ **Firmada y enviada a MinSalud** | MinSalud recibió el RDA |
| ✖ **Firmada · error al enviar a MinSalud** | La historia está firmada, pero el RDA fue rechazado: revise el Historial RDA (sección 6) |

Junto a la casilla **Firmar** aparece **"Falta: motivo, antecedentes, diagnóstico"** (lo que aplique) o **"✔ Lista para firmar"**. Las pestañas con datos pendientes se marcan en rojo.

### 3.3 Firmar

1. Marque la casilla **Firmar**.
2. Pulse **Guardar** y confirme con **Aceptar**.
3. El SIM firma la historia y envía el RDA a MinSalud **en segundo plano**: puede seguir trabajando. En la esquina de la pantalla aparece un aviso con el resultado del envío.

> **Importante:** una historia firmada **no se puede modificar** (Resolución 3100). Si intenta guardar cambios, el SIM lo impide y deja registro del intento. Si necesita corregir una historia firmada, comuníquese con el administrador del sistema: la corrección se hace con una nota adicional (adenda), nunca cambiando el original.

---

## 4. Endoscopia

1. Abra **ARCHIVO › Estudios › Endoscopia** y seleccione el paciente.
2. Según el tipo de estudio, las pestañas cambian:

| Estudio | Pestañas |
|---|---|
| Endoscopia | Esófago, Estómago, Duodeno |
| Colonoscopia | Inspección, Tacto, Colonoscopia |
| Rectoscopia | Inspección, Tacto, Rectoscopia |

3. Para poder firmar son obligatorios: médico que solicita, indicación, descripción, los tres campos del estudio, diagnóstico (texto y código), equipo y, si se tomó biopsia, su descripción.
4. Al guardar, el SIM pregunta **"¿Desea firmar el estudio?"**. Si responde **Sí**, el estudio queda firmado y se envía el RDA del procedimiento a MinSalud.

> Mientras MinSalud no habilite algunos códigos CUPS de endoscopia, estos envíos pueden aparecer con error en el Historial RDA. No es una falla del SIM; el reenvío se hará cuando MinSalud los habilite.

---

## 5. Captura de imágenes y video

1. Abra **ARCHIVO › Estudios › Imágenes**, seleccione el paciente y pulse **Nueva Historia**.
2. **Tomar una foto:** pulse **Guardar Historia**. La imagen aparece en la galería de la derecha.
3. **Grabar video:** pulse **Grabar Video**. Arriba aparece el contador (horas:minutos:segundos). Para terminar, pulse **Detener Grabacion**.

| Archivo | Dónde queda |
|---|---|
| Fotos | `C:\estudios\<número de orden>\` |
| Videos | `C:\videos\` |

**Si la cámara pierde la señal** (aparece "No encontró ninguna webcam"):
- Durante una grabación: el SIM detiene la grabación, **guarda el video hasta ese momento** y muestra un solo aviso.
- Al tomar una foto: el SIM avisa **"No hay señal de la cámara"** y no guarda nada.
- Revise el cable y el puerto USB del capturador de video (mejor un puerto trasero del computador, sin extensiones) y que ningún otro programa esté usando la cámara.

---

## 6. Historial RDA (envíos a MinSalud)

Abra **CONFIGURACIÓN › Sistema › Historial RDA**.

### 6.1 Qué se ve

- **Arriba**, el ambiente al que se está enviando: **● PRODUCCIÓN** (envío oficial) o **● PRUEBAS (SANDBOX)**.
- **Cuatro tarjetas:** envíos en el periodo, aceptados por MinSalud, con error por resolver y errores ya corregidos.
- **Filtros:**
  - **Periodo:** hoy, últimos 7 días, últimos 30 días o todo.
  - **Mostrar:** todos, aceptados, con error por resolver o errores ya corregidos.
  - **Buscar:** paciente, documento u orden.
  - **Ambiente:** producción, pruebas o todos. Por defecto muestra el ambiente activo; lo enviado al ambiente de pruebas se conserva solo como soporte.
- **Detalle:** al seleccionar un envío se ve el paciente, la orden, la fecha, el ambiente, el resultado explicado en lenguaje sencillo y **qué hacer**.

### 6.2 Botones

| Botón | Para qué |
|---|---|
| **Reenviar a MinSalud** | Vuelve a enviar un envío con error, después de corregir la causa. Solo se activa para errores del ambiente activo |
| **Copiar código MinSalud** | Copia el identificador que MinSalud asignó a un envío aceptado (útil para soporte) |
| **Ver respuesta técnica** | Muestra la respuesta completa de MinSalud, para soporte técnico |

### 6.3 Errores frecuentes y qué hacer

| Mensaje o causa | Qué significa | Qué hacer |
|---|---|---|
| **MPI-001** · "No se encuentra a dicho paciente…" | MinSalud no encuentra al paciente con ese tipo y número de documento | Verifique el documento con el paciente, corríjalo en ADMINISTRACIÓN › Usuarios y pulse **Reenviar** |
| "El sexo biológico… no coincide" | El sexo registrado en el SIM es distinto al de la Registraduría | Corrija el sexo del paciente en Usuarios y reenvíe |
| "…has incorrect display…" (CIE-10) | La descripción del diagnóstico no es la oficial | El SIM la corrige y reintenta solo. Si vuelve a fallar, avise a soporte |
| Título de un capítulo CIE-10 (K580, K85X, M45X) | Error de la plataforma de MinSalud | No reenvíe; está reportado a MinSalud |
| CUPS no reconocido (error 6007) | MinSalud aún no acepta ese procedimiento | No reenvíe; se reenviará cuando MinSalud lo habilite |
| **403** · "No tienes acceso a esta operación…" | MinSalud no ha habilitado la producción para la institución | Avise al administrador; no es un error del registro |
| "No fue posible obtener un token…" | Credenciales vencidas o incorrectas | Avise al administrador (sección 7) |
| "Sin configuración de interoperabilidad RDA" | No se pudo leer la configuración (problema pasajero de conexión) | Pulse **Reenviar**. Si se repite, avise al administrador |

---

## 7. Interoperabilidad (solo administrador)

Abra **CONFIGURACIÓN › Sistema › Interoperabilidad**.

1. **Ambiente que se está viendo:** con **Sandbox (pruebas)** o **Producción** se muestra la configuración guardada de cada uno; las credenciales no se mezclan.
2. **Datos que entrega MinSalud** para cada ambiente: Tenant ID, Client ID, Client Secret, Subscription Key, URL de autorización, URL base de la API y **Scope**. Los datos del prestador (código de habilitación REPS y NIT sin dígito de verificación) se registran en el mismo formulario.
3. **Probar conexión:** verifica que MinSalud acepte las credenciales.
4. **Guardar:** guarda la configuración del ambiente que se está viendo.
5. **Usar este ambiente para los envíos:** deja ese ambiente como el que usan **todos** los envíos. El SIM verifica las credenciales y pide confirmación. Al lado de los botones se indica cuál está en uso.
6. **Pestaña "Pruebas (sandbox)":** envía datos de prueba; solo funciona cuando el ambiente activo es Sandbox.

> Las credenciales son confidenciales: no las comparta por correo ni las escriba en documentos. Solo el administrador debe tener acceso a esta pantalla.

---

## 8. Versión instalada

Pulse **Acerca de**. La versión aparece como **"Versión 6.0.0 · compilación 6.0.2612.1"**. Indique ese número al reportar cualquier problema a soporte.

## 9. Soporte

Al reportar un problema indique:
- la versión (sección 8);
- la pantalla y la orden o el paciente afectado;
- el mensaje exacto o una captura de pantalla donde se vean la fecha y la hora;
- para el RDA, el texto de **Ver respuesta técnica** del Historial RDA.

Contacto de soporte: [NOMBRE · CORREO · TELÉFONO]
