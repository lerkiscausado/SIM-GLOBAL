# Manual de usuario · SIM – Sistema Integrado Médico

**Versión 6.0.0** (compilación 6.0.2612.1, diciembre de 2026) · Ados Software y Diseños S.A.S.

> Este archivo se genera a partir de los capítulos de `Documentacion/manual/`, que son los que muestra el SIM en **Ayuda › Ayuda de Producto** (o con F1). Para cambiar el manual edite los capítulos, no este archivo.

## Contenido

- **Primeros pasos**
  - [Primeros pasos](#primeros-pasos)
  - [Flujo de atención de un paciente](#flujo-de-atencion-de-un-paciente)
- **Archivo**
  - [Órdenes de atención (nueva orden)](#ordenes-de-atencion-nueva-orden)
  - [Consultar órdenes y estudios](#consultar-ordenes-y-estudios)
  - [Auditoría de órdenes](#auditoria-de-ordenes)
  - [Agenda](#agenda)
  - [Historia clínica](#historia-clinica)
  - [Endoscopia](#endoscopia)
  - [Imágenes y video](#imagenes-y-video)
  - [Otros estudios](#otros-estudios)
  - [Registro de anestesia](#registro-de-anestesia)
  - [Impresión de órdenes médicas](#impresion-de-ordenes-medicas)
- **Administración**
  - [Pacientes](#pacientes)
  - [Cargos y empleados](#cargos-y-empleados)
  - [Contratación: entidades, contratos y tarifas](#contratacion-entidades-contratos-y-tarifas)
  - [Complementos de salud](#complementos-de-salud)
  - [Plantillas](#plantillas)
- **Contable**
  - [Facturación](#facturacion)
- **Configuración**
  - [Encabezado, pie de página, logo y firma](#encabezado-pie-de-pagina-logo-y-firma)
  - [Usuarios, seguridad y privilegios](#usuarios-seguridad-y-privilegios)
  - [Auditoría](#auditoria)
  - [Interoperabilidad con MinSalud (configuración)](#interoperabilidad-con-minsalud-configuracion)
  - [Historial RDA (envíos a MinSalud)](#historial-rda-envios-a-minsalud)
- **Ayuda y soporte**
  - [Preguntas frecuentes](#preguntas-frecuentes)
  - [Errores frecuentes y qué hacer](#errores-frecuentes-y-que-hacer)
  - [Soporte técnico](#soporte-tecnico)
  - [Glosario](#glosario)

---

# Primeros pasos

## Primeros pasos

El **SIM – Sistema Integrado Médico** es el software de Ados Software y Diseños S.A.S. para la gestión clínica y administrativa de la institución: órdenes, agenda, historia clínica, estudios de endoscopia, imágenes, facturación y el envío del Resumen Digital de Atención (RDA) a MinSalud.

### Ingresar al sistema

1. Abra el SIM desde el acceso directo del escritorio.
2. Escriba su **usuario** y **contraseña**.
3. Elija la **licencia** (la institución) y pulse **Ingresar**.

Si olvidó su contraseña, pídale al administrador del sistema que la restablezca en **Configuración › Usuarios**. Para cambiarla usted mismo, use **Configuración › Seguridad**.

### La ventana principal

En la parte superior está el **menú**, organizado en pestañas:

| Pestaña | Para qué sirve |
|---|---|
| **Archivo** | El trabajo diario: órdenes, agenda, historia clínica, endoscopia, imágenes, otros estudios, anestesia e impresiones |
| **Administración** | Los datos base: pacientes, empleados, entidades, contratos, tarifas, CUPS, diagnósticos, plantillas |
| **Contable** | Facturación |
| **Configuración** | Usuarios del sistema, contraseñas, privilegios, auditoría, encabezados e interoperabilidad con MinSalud |
| **Ayuda** | Este manual, soporte técnico y la versión del programa |

A la derecha del menú se ve el nombre del usuario que inició sesión. Cada usuario ve solo las opciones que su perfil tiene habilitadas (ver [Usuarios, seguridad y privilegios](#usuarios-seguridad-y-privilegios)).

### Trabajar con varias ventanas

Las pantallas de trabajo (Historia, Endoscopia, Imágenes, etc.) se abren dentro de la ventana principal. Puede tener varias abiertas a la vez y pasar de una a otra con **Cambiar ventana**. Si intenta abrir una pantalla que ya está abierta, el SIM le avisa "Esta ventana se encuentra abierta".

### Ayuda con F1

En cualquier pantalla pulse **F1** para abrir este manual directamente en el capítulo de esa pantalla. También puede abrirlo desde **Ayuda › Ayuda de Producto**. Use la casilla **Buscar en el manual** para encontrar cualquier tema.

### Colores y avisos comunes

- La **franja azul** de cada pantalla indica su nombre y para qué sirve.
- Los **campos de solo lectura** se ven en azul claro.
- Los mensajes de confirmación (por ejemplo, "¿Desea firmar…?") piden que confirme antes de una acción que no se puede deshacer.

### Cerrar sesión

Use **Cerrar sesión** en el menú para cambiar de usuario sin cerrar el programa. Cierre siempre su sesión si comparte el computador.

## Flujo de atención de un paciente

Este es el recorrido normal de un paciente en el SIM, de la cita a la factura. Cada paso enlaza a su capítulo.

| Paso | Quién | Dónde | Resultado |
|---|---|---|---|
| 1. Registrar o actualizar al paciente | Recepción | [Pacientes](#pacientes) | Datos completos y correctos del paciente |
| 2. Asignar la cita (opcional) | Recepción | [Agenda](#agenda) | Cita en la agenda del especialista |
| 3. Crear la orden de atención | Recepción | [Órdenes de atención](#ordenes-de-atencion-nueva-orden) | Orden con contrato, médico y estudios a realizar |
| 4. Atender | Médico | [Historia clínica](#historia-clinica), [Endoscopia](#endoscopia), [Otros estudios](#otros-estudios) | Historia o informe del estudio |
| 5. Capturar imágenes o video | Médico / auxiliar | [Imágenes y video](#imagenes-y-video) | Fotos y video del procedimiento |
| 6. Registro de anestesia | Anestesiólogo | [Registro de anestesia](#registro-de-anestesia) | Registro firmado |
| 7. Firmar | Médico | En la misma pantalla de atención | La atención queda cerrada y no se puede modificar |
| 8. Envío a MinSalud | Automático | [Historial RDA](#historial-rda-envios-a-minsalud) | Resumen Digital de Atención enviado |
| 9. Auditar y facturar | Facturación | [Auditoría de órdenes](#auditoria-de-ordenes), [Facturación](#facturacion) | Factura y RIPS |

### Estados de una orden

| Estado | Significado |
|---|---|
| **PENDIENTE** | Creada, aún no atendida. Es el único estado en que la orden se puede editar |
| **ATENDIDO** | Todos sus estudios o consultas fueron atendidos y firmados |
| **CANCELADA** | Anulada; no se atiende ni se factura |

> Antes de firmar revise bien la información: una historia o un estudio firmado **no se puede modificar** (Resolución 3100). Las correcciones se hacen por los mecanismos de auditoría descritos en [Auditoría](#auditoria).

---

# Archivo

## Órdenes de atención (nueva orden)

La orden de atención registra qué se le va a hacer al paciente, con qué contrato y con qué médico. Sin orden no se puede abrir la historia, el estudio ni facturar.

**Dónde:** Archivo › Orden de atención › **Nuevo**.

### Crear una orden

1. En la lista de la izquierda busque y seleccione al **paciente**. Si no existe, pulse **Registro de Usuarios** para crearlo (ver [Pacientes](#pacientes)). La pestaña **Pacientes Agendados** muestra los pacientes con cita.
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

### Editar o cancelar una orden

- Seleccione la orden en la pestaña **Órdenes** y pulse **Editar**. Solo se pueden editar órdenes en estado **PENDIENTE**; una orden atendida o cancelada no se modifica.
- Si otro usuario tiene la orden abierta, el SIM avisa "La orden está ocupada por otro usuario".
- Para anularla, pulse **Cancelar** y confirme. No se puede cancelar una orden ya atendida.
- Una orden no puede quedar sin servicios: para cambiar un estudio, agregue primero el correcto y luego elimine el incorrecto. No se puede eliminar un estudio que ya tiene fotos capturadas o un informe guardado.

### Mensajes frecuentes

| Mensaje | Qué hacer |
|---|---|
| "No ha seleccionado el paciente" | Seleccione el paciente en la lista antes de pulsar Nuevo |
| "Debe Seleccionar el Contrato" / "Debe seleccionar el médico" / "Debe seleccionar el Tipo de Estudio" | Complete esos campos |
| "Falta los servicios a prestar al paciente" | Agregue al menos un estudio |
| "Número de consecutivo ya existe" | Revise el consecutivo del estudio |
| "Solo se puede editar la Orden si está en estado PENDIENTE" | La orden ya fue atendida o cancelada |

## Consultar órdenes y estudios

Muestra las órdenes y estudios registrados, para buscarlos, ver su estado, revisar el informe e imprimirlo.

**Dónde:** Archivo › Orden de atención › **Consultar**.

### Uso

1. Por defecto se listan las órdenes del **año actual**. Para ver otro año, haga clic derecho en la lista y elija **Filtrar por Año**.
2. Use los filtros de las columnas para buscar por paciente, fecha, estudio o estado.
3. Seleccione un estudio y, con clic derecho, elija:

| Opción | Qué hace |
|---|---|
| **Vista Previa Reporte** | Muestra el informe del estudio en pantalla |
| **Imprimir Reporte** | Imprime el informe |
| **Exportar Listado a Excel / a PDF** | Exporta la lista que está viendo |
| **Actualizar Listado** | Vuelve a cargar la información |

Si el estudio no se ha atendido, el SIM avisa en qué estado se encuentra.

## Auditoría de órdenes

Antes de facturar, las órdenes atendidas se revisan y se pasan a la lista de **órdenes auditadas**, que es la que se usa en [Facturación](#facturacion).

**Dónde:** Archivo › Orden de atención › **Auditoría de Órdenes**.

### Uso

1. En **Órdenes Atendidas** revise cada orden: paciente, contrato, entidad, autorización, estudio, CUPS, valor, copago y neto.
2. Para ver el detalle de una orden, selecciónela y pulse **Detalle de Orden**.
3. Pase las órdenes revisadas a **Órdenes Auditadas**:
   - **Agregar Una**: la orden seleccionada.
   - **Agregar Todo**: todas las órdenes de la lista.
4. Si se equivocó, devuélvalas con **Eliminar Una** o **Eliminar Todo**.
5. Con clic derecho puede **Imprimir Listado** o exportarlo a **Excel** o **PDF**.

> Una orden con datos errados (contrato, autorización, valores) debe corregirse en [Órdenes de atención](#ordenes-de-atencion-nueva-orden) antes de auditarla.

## Agenda

Permite asignar, modificar y cancelar citas de los especialistas.

**Dónde:** Archivo › Orden de atención › **Agenda**.

### Consultar la agenda

1. Elija el **Especialista** y la fecha.
2. La lista **Agenda del Día** muestra las citas: hora, paciente, identificación, cita, entidad, quién la asignó y el especialista.

### Asignar una cita

1. Seleccione el **especialista** y la **fecha**. La fecha no puede ser anterior a hoy.
2. Seleccione el horario libre en la agenda.
3. Seleccione el **paciente** (Usuario). Si no existe, créelo con **Registro de Usuarios**.
4. Elija la **Entidad o Contrato** y el **Tipo de Estudio** o estudio a realizar.
5. Registre la **Fecha Solicitud** (cuándo pidió la cita el paciente) y la **Fecha Solicitada** (la fecha que deseaba). Ambas son obligatorias y sirven para los indicadores de oportunidad.
6. Pulse **Guardar**. Si el paciente tiene correo registrado, el SIM le envía un correo confirmando la cita.

### Modificar o cancelar

- **Editar Agenda**: cambia una cita existente (solo citas de hoy en adelante).
- **Cancelar Cita**: cancela la cita seleccionada. Algunas citas no se pueden cancelar (por ejemplo, si ya fueron atendidas).
- **Eliminar Registro**: elimina un registro de agenda que no tiene citas.
- **Configuración**: define los horarios de atención de cada especialista *(solo administradores)*.
- **Imprimir**: imprime la agenda del día.

| Mensaje | Qué hacer |
|---|---|
| "La Fecha seleccionada no puede ser MENOR a la fecha Actual" | Elija hoy o una fecha futura |
| "No se encontraron registros para ese médico y fecha" | El especialista no tiene agenda configurada ese día |
| "Debe Seleccionar un Usuario / un Contrato / un Estudio" | Complete el dato indicado |

## Historia clínica

**Dónde:** Archivo › Estudios › **Historia**.

### Abrir la historia

1. En **Pacientes por Atender** (a la izquierda) aparecen los pacientes con orden pendiente. Pulse **Actualizar Pacientes** para refrescar la lista.
2. Seleccione el paciente y pulse **Nuevo**.
3. En **Historias Anteriores** puede ver las atenciones previas del paciente; seleccione una y pulse **Vista Previa Historias Clínicas** para leerla.

### Estado de la historia

El encabezado azul muestra el estado:

| Estado | Significado |
|---|---|
| ● **Borrador** | Aún no se ha firmado; se puede modificar |
| ● **Firmada** | Firmada; ya no se puede modificar |
| ✔ **Firmada y enviada a MinSalud** | MinSalud recibió el Resumen Digital de Atención (RDA) |
| ✖ **Firmada · error al enviar a MinSalud** | La historia está firmada, pero el RDA fue rechazado: revise el [Historial RDA](#historial-rda-envios-a-minsalud) |

Junto a la casilla **Firmar** aparece **"Falta: motivo, antecedentes, diagnóstico"** (lo que aplique) o **"✔ Lista para firmar"**. Las pestañas con datos pendientes se marcan en rojo.

### Diligenciar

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

#### Diagnósticos CIE-10

1. Busque el diagnóstico por código o nombre.
2. Agréguelo con el botón **Agregar Diagnósticos**: la **flecha roja hacia abajo** agrega el diagnóstico; la **flecha hacia arriba** lo quita de la lista.
3. Debe haber **al menos un diagnóstico CIE-10** para poder firmar. La historia debe estar guardada antes de agregar diagnósticos, medicamentos o exámenes.

### Guardar y firmar

1. Pulse **Guardar** cuantas veces quiera mientras la historia esté en borrador.
2. Cuando esté completa, marque la casilla **Firmar**, pulse **Guardar** y confirme el mensaje "¿Desea Firmar la Historia? Si continúa no se podrán hacer cambios".
3. El SIM firma la historia, cierra la atención y envía el RDA a MinSalud **en segundo plano**: puede seguir trabajando. En la esquina de la pantalla aparece un aviso con el resultado del envío.
4. El SIM pregunta si desea imprimir la historia.

> **Importante:** una historia firmada **no se puede modificar** (Resolución 3100). Si intenta guardar cambios, el SIM lo impide y deja registro del intento. Para corregir una historia firmada comuníquese con el administrador del sistema (ver [Auditoría](#auditoria)).

### Mensajes frecuentes

| Mensaje | Qué hacer |
|---|---|
| "Campo … es Obligatorio" | Complete el campo indicado |
| "Diagnóstico CIE10 es obligatorio" | Agregue al menos un diagnóstico |
| "Debe Guardar la historia para agregar …" | Pulse Guardar y luego agregue el ítem |
| "La historia clínica no se pudo firmar. Verifique si fue guardada." | Guarde de nuevo y vuelva a firmar; si persiste, avise a soporte |

## Endoscopia

Informe de los estudios endoscópicos: endoscopia digestiva alta, colonoscopia y rectoscopia.

**Dónde:** Archivo › Estudios › **Endoscopia**.

### Abrir el estudio

1. En **Pacientes por Atender** seleccione el paciente. Con **Seleccionar Mes** puede ver los pacientes de otro mes; **Actualizar Pacientes** refresca la lista.
2. Pulse **Nueva Historia**. En **Estudios Anteriores** puede revisar estudios previos del paciente con **Vista Previa Estudios Anteriores**.

### Diligenciar

Las pestañas del informe cambian según el estudio:

| Estudio | Pestañas |
|---|---|
| Endoscopia | Esófago, Estómago, Duodeno |
| Colonoscopia | Inspección, Tacto, Colonoscopia |
| Rectoscopia | Inspección, Tacto, Rectoscopia |

Además se registran: **Médico que Solicita**, **Indicación**, **Descripción**, **Diagnóstico** (texto), **Diagnóstico CIE10**, **Equipo**, **Anestesiólogo**, **Medicación Administrada**, **Procedimientos Terapéuticos** y **Toma de Biopsia** (si es SÍ, describa la biopsia).

#### Plantillas

Para no escribir desde cero, elija una **Plantilla** y pulse **Aplicar Plantilla a Informe**. La plantilla **reemplaza** lo que ya esté escrito en el informe. Las plantillas se crean en [Plantillas](#plantillas).

#### Imágenes del informe

Pulse **Seleccionar Imágenes Capturadas** para elegir las fotos que salen en el informe impreso. Las fotos se toman en [Imágenes y video](#imagenes-y-video).

### Guardar y firmar

1. Pulse **Guardar Historia**.
2. El SIM pregunta **"¿Desea firmar el estudio? Si continúa no se podrán hacer cambios"**. Si responde **Sí**, el estudio queda firmado y se envía a MinSalud el RDA del procedimiento.
3. El SIM pregunta si desea imprimir el estudio.

Para firmar son obligatorios: médico que solicita, indicación, descripción, los campos del estudio, diagnóstico (texto y código CIE-10), equipo y, si se tomó biopsia, su descripción.

| Mensaje | Qué hacer |
|---|---|
| "El campo … es obligatorio" / "No ha seleccionado el equipo" | Complete el dato indicado |
| "Realizó una descripción en Toma de Biopsia, debe seleccionar SI…" | Marque SÍ en Toma de Biopsia o borre la descripción |
| "Se ha perdido la conexión al intentar guardar el Estudio" | Revise la red y pulse Guardar de nuevo |

> Mientras MinSalud no habilite algunos códigos CUPS de endoscopia, estos envíos pueden aparecer con error en el [Historial RDA](#historial-rda-envios-a-minsalud). No es una falla del SIM.

## Imágenes y video

Captura de fotos y video del procedimiento desde el capturador de video del equipo de endoscopia.

**Dónde:** Archivo › Estudios › **Imágenes**.

### Tomar fotos

1. Seleccione el paciente y pulse **Nueva Historia**. En pantalla se ve la imagen de la cámara.
2. Pulse **Guardar Historia** cada vez que quiera tomar una foto. La imagen aparece en la galería de la derecha.

### Grabar video

1. Pulse **Grabar Video**. Arriba aparece el contador de tiempo (horas:minutos:segundos).
2. Para terminar pulse **Detener Grabación**.

### Dónde quedan los archivos

| Archivo | Carpeta |
|---|---|
| Fotos | `C:\estudios\<número de orden>\` |
| Videos | `C:\videos\` |

### Si la cámara pierde la señal

Cuando aparece "No encontró ninguna webcam":
- **Durante una grabación**, el SIM detiene la grabación, **guarda el video hasta ese momento** y muestra un solo aviso.
- **Al tomar una foto**, el SIM avisa "No hay señal de la cámara" y no guarda nada.

Revise:
1. El cable y el puerto USB del capturador de video (mejor un puerto trasero del computador, sin extensiones).
2. Que ningún otro programa esté usando la cámara.
3. En Windows, desactive la "suspensión selectiva de USB" en las opciones de energía.

Puede comprobar si el equipo detecta la cámara en [Soporte técnico](#soporte-tecnico) › **Ejecutar diagnóstico**.

## Otros estudios

Informe de estudios distintos a la endoscopia (estudios especiales), con plantilla, diagnóstico e imágenes.

**Dónde:** Archivo › Estudios › **Otros Estudios**.

### Uso

1. En **Pacientes por Atender** seleccione el paciente (con **Seleccionar Mes** puede cambiar de mes) y pulse **Nueva Historia**.
2. Registre el **Médico que Solicita**, el **Reporte de Estudio** y el **Diagnóstico CIE10**. Puede partir de una **Plantilla** con **Aplicar Plantilla a Informe**; la plantilla reemplaza el texto que haya.
3. Con **Seleccionar Imágenes Capturadas** elija las fotos del informe.
4. Pulse **Guardar Historia** y confirme si desea **firmar** el estudio. Firmado, ya no se puede modificar.
5. El SIM pregunta si desea imprimirlo, con o sin encabezado.

Son obligatorios el médico que solicita y el diagnóstico.

## Registro de anestesia

Registro del manejo anestésico del procedimiento: monitoreo, medicamentos, complicaciones y resumen.

**Dónde:** Archivo › Estudios › **Registro Anestesia**.

### Uso

1. En **Pacientes por Atender** seleccione el paciente (se ven orden, estudio, CUPS y especialista) y pulse **Nuevo**. El endoscopista y el procedimiento se toman de la orden.
2. Registre el **Auxiliar de Anestesia**.
3. En **Monitoreo**, agregue una fila por cada toma con su **Hora**: O2, FC, FR, TA, PVC, saturación (SAT O) y demás valores. Use agregar o eliminar hora para manejar las filas.
4. En **Drogas Administradas**, elija el **medicamento**, escriba la **dosis** y pulse **Agregar Medicamentos**.
5. Registre **Complicaciones** (obligatorio indicar si hubo o no), **Posición**, **Manejo de vía aérea** y **Observaciones**.
6. Escriba el **Resumen de Manejo Anestésico** (obligatorio).
7. Pulse **Guardar** y confirme si desea **firmar**. Firmado, ya no se puede modificar.

| Mensaje | Qué hacer |
|---|---|
| "El registro de Anestesia para este paciente ya fue Registrado" | Ese paciente ya tiene registro para la orden |
| "No ha seleccionado complicaciones" | Indique si hubo complicaciones |
| "Falta colocar la dosis" / "Este Medicamento ya fue agregado" | Revise la medicación |

Para imprimir el registro use **Imprimir › Registro de Anestesia** en el menú *(si su perfil lo tiene habilitado)*.

## Impresión de órdenes médicas

Imprime las órdenes médicas que el médico registró en la pestaña **Órdenes Médicas** de la [Historia clínica](#historia-clinica).

**Dónde:** Archivo › Reportes › Imprimir › **Órdenes Médicas**.

El submenú tiene cuatro opciones:

| Opción | Imprime |
|---|---|
| **Laboratorios** | Exámenes de laboratorio ordenados |
| **Estudios Diagnósticos** | Estudios diagnósticos ordenados |
| **Procedimientos** | Procedimientos ordenados |
| **Medicamentos** | La fórmula médica |

Seleccione primero la orden o el paciente en la pantalla de atención y luego la opción de impresión. Las mismas impresiones están disponibles desde los botones de imprimir de cada pestaña de la historia clínica.

---

# Administración

## Pacientes

Registro de los datos de los pacientes (en el SIM se llaman "usuarios").

**Dónde:** Administración › Terceros › **Pacientes**. También se abre desde **Registro de Usuarios** en Órdenes y Agenda.

### Registrar un paciente

1. Pulse **Nuevo**.
2. Diligencie los datos:

| Campo | Observación |
|---|---|
| **Tipo de Id** e **Identificación** | Obligatorios. Deben coincidir con el documento del paciente: MinSalud los valida contra la Registraduría |
| **Nombres** y **Apellidos** | Primer nombre y primer apellido son obligatorios |
| **Fec. Nacimiento** y **Edad** | Obligatorios |
| **Sexo** | El sexo biológico, como figura en el documento. Si no coincide con la Registraduría, MinSalud rechaza el RDA |
| **País de nacimiento**, **Etnia**, **Discapacidad**, **Identidad de género** | Datos que exige el RDA de MinSalud |
| **Departamento**, **Municipio**, **Ciudad**, **Dirección** | Residencia del paciente |
| **Teléfonos**, **Email** | El correo se usa para confirmar citas; debe tener formato válido |
| **Estado civil** | Opcional |
| **Foto** | Resolución máxima 320 píxeles |

3. Pulse **Guardar**.

### Buscar y editar

- Use la lista para buscar por identificación o nombre. Con clic derecho: **Actualizar Listado** o **Mostrar Todos los Registros**.
- Seleccione el paciente, pulse **Editar**, haga los cambios y pulse **Guardar**.

| Mensaje | Qué hacer |
|---|---|
| "Ya existe un usuario registrado con este número" | El paciente ya existe: búsquelo y edítelo |
| "El correo electrónico ingresado está errado" | Corrija el correo |

> Para corregir el documento de un paciente que ya tiene atenciones firmadas, use [Auditoría](#auditoria): el cambio queda registrado con su concepto.

## Cargos y empleados

**Dónde:** Administración › Talento Humano › **Cargos** y **Empleados**.

### Cargos

Lista de cargos de la institución (médico, auxiliar, recepción, etc.).
- **Nuevo** → escriba el **Nombre** → **Guardar**.
- Para modificar: seleccione el cargo, pulse **Abrir**, cambie y **Guardar**.

### Empleados y especialistas

Cada persona que usa el SIM o que atiende pacientes se registra como empleado. Los médicos son los empleados con **especialidad** y **registro médico**.

1. Pulse **Nuevo**.
2. Diligencie:

| Campo | Observación |
|---|---|
| **Nombre** | Obligatorio |
| **Tipo de identificación** e **Identificación** | Obligatorios para los médicos: MinSalud verifica al profesional en RETHUS |
| **Primer y segundo nombre, primer y segundo apellido** | Por separado, como en el documento. Los exige el RDA |
| **Cargo** | Obligatorio |
| **Especialidad** | Obligatoria |
| **Registro Médico** | Número del registro profesional |
| **Firma** | Imagen de la firma del médico; se imprime en historias e informes |

3. Pulse **Guardar**. Para modificar: seleccione, **Abrir**, cambie y **Guardar**.

> Si un médico tiene la identificación o los nombres incompletos, los RDA de sus atenciones pueden ser rechazados por MinSalud.

El usuario y la contraseña con que el empleado entra al SIM se crean en [Usuarios del sistema](#usuarios-seguridad-y-privilegios).

## Contratación: entidades, contratos y tarifas

Estos datos definen **quién paga** cada atención y **cuánto vale**. Se configuran en este orden: tarifa → entidad → contrato → subentidad.

**Dónde:** Administración › Contratación.

### Tarifas

Una tarifa es la lista de servicios con su valor.

1. Pulse **Nuevo** y escriba el **Nombre Tarifa**.
2. Agregue cada servicio: **Código**, **Tipo Estudio**, **Código CUPS**, **Tipo Atención** y **Valor** (todos obligatorios), y pulse agregar.
3. Pulse **Guardar**. Una tarifa no puede quedar sin servicios.
- Para modificar: seleccione la tarifa, **Abrir**, cambie y **Guardar**.
- Una tarifa que está asignada a un contrato no se puede inactivar.

### Entidades

Las EPS, aseguradoras, empresas o particulares que pagan los servicios.
- **Nuevo** → **Código** (obligatorio, único), **Nombre** (obligatorio), **NIT** y **Dirección** → **Guardar**.

### Contratos

El acuerdo con una entidad: vigencia y tarifa.
1. **Nuevo** → escriba **Nombre** y **Número**.
2. Elija la **Entidad**, la **Tarifa**, el **Tipo de Contrato** y la **Empresa o Licencia**.
3. Registre **Fecha de Inicio** y **Fecha Final** (obligatorias; la final no puede ser anterior a la inicial), **Valor Convenio**, **Contacto**, **Teléfono**, **Correo** y **Observaciones**.
4. **Guardar**.

### Subentidades

Divisiones de un contrato (por ejemplo, un plan o un programa de la EPS).
- **Nuevo** → **Nombre** y **Contrato** (obligatorios) → **Guardar**.

> El valor que se cobra en cada orden sale de la tarifa del contrato elegido. Si un valor sale errado en la orden, revise la tarifa.

## Complementos de salud

Catálogos que usan las historias, los estudios y las órdenes.

**Dónde:** Administración › Complementos Salud.

Todas estas pantallas funcionan igual: **Nuevo** para crear, seleccionar y **Editar** (o **Abrir**) para modificar, y **Guardar**.

| Catálogo | Datos | Observación |
|---|---|---|
| **Especialidades** | Nombre | Se asignan a los empleados médicos |
| **Medicamentos** | Código y nombre | Se usan en la formulación y en el registro de anestesia |
| **CUPS** | Código, nombre y servicio | Código único. Debe ser el código oficial: se envía a MinSalud en el RDA y en los RIPS |
| **Diagnósticos** | Código y nombre CIE-10 | Código único. El nombre debe ser **el texto oficial CIE-10**: si no coincide, MinSalud rechaza el RDA. No cambie los nombres de los diagnósticos |
| **Equipos de Apoyo** | Nombre, marca y modelo | Equipos de endoscopia que se eligen en el informe |

> Los diagnósticos se alinearon con el texto oficial CIE-10 de MinSalud en diciembre de 2026. Si agrega un diagnóstico nuevo, copie el nombre exacto de la tabla oficial.

## Plantillas

**Dónde:** Administración › Plantillas.

### Plantillas de informes

Textos predefinidos que el médico aplica en [Endoscopia](#endoscopia) u [Otros estudios](#otros-estudios) con **Aplicar Plantilla a Informe**, para no escribir el informe desde cero.

1. Pulse **Nueva Historia** (crear plantilla).
2. Escriba el **Nombre de la Plantilla** y elija el **Tipo de Estudio** y el **Especialista** (los tres son obligatorios). Cada médico puede tener sus propias plantillas.
3. Escriba el contenido de cada campo del informe: descripción, campos del estudio y diagnóstico.
4. Pulse **Guardar Historia**.
- Para modificar: selecciónela en la lista **Plantillas**, pulse **Editar**, cambie y guarde.

### Plantilla de consentimiento

Texto del consentimiento informado por tipo de procedimiento.
1. Pulse **Nuevo**.
2. Elija la **Empresa o Licencia** y el **Tipo Consentimiento**, y escriba la **Descripción** (el texto del consentimiento). Los tres son obligatorios.
3. Pulse **Guardar**.

---

# Contable

## Facturación

Genera las facturas de las órdenes auditadas, imprime los soportes y genera los RIPS.

**Dónde:** Contable › Facturación › **Factura**.

### Facturar servicios (por entidad)

1. Primero las órdenes deben estar auditadas (ver [Auditoría de órdenes](#auditoria-de-ordenes)).
2. Pulse **Nueva Factura** y elija el **Cliente o Entidad** y el **Contrato**.
3. En **Ordenes Auditadas** aparecen las órdenes pendientes por facturar. Páselas a **Órdenes a Facturar** con **Agregar Orden** o **Agregar Todas las Órdenes** (y devuélvalas con **Eliminar Orden** / **Eliminar Todas las Órdenes**).
4. Revise **Fecha Expedición**, **Fecha Vencimiento** y el **Número de Factura** (obligatorios; el número no se puede repetir), las **Observaciones** y los totales: subtotal, descuento, IVA y total.
5. Pulse **Guardar Factura**. El SIM pregunta si desea imprimirla.

### Facturar productos o por concepto

- **Facturar Productos**: elija el cliente, agregue productos con cantidad y valor unitario (no puede superar la existencia en inventario), registre la forma y el medio de pago, y guarde.
- **Factura con Concepto**: factura un concepto libre (obligatorio) con su valor.

### Consultar, imprimir y anular

- **Facturas Generadas** lista las facturas; seleccione una para ver su **Detalle**.
- **Imprimir**: Factura Resumida, Factura Detallada o **Relación de la Factura** (listado de órdenes incluidas).
- **Anular Factura**: pide confirmación. No se puede anular una factura con recibos de caja asociados.

### RIPS

En la pestaña **Rips** agregue las facturas a reportar (**Agregar Factura RIPS** o **Agregar Todas**) y genere los archivos:
- **Rips JSON**: el formato vigente del Ministerio.
- Archivos planos: formato anterior.
- **Exportar Excel**: listado de apoyo.

El SIM avisa "Archivo creado correctamente" o el error al crear el archivo.

> Revise que los pacientes, CUPS, diagnósticos y autorizaciones estén correctos en la orden antes de facturar: son los datos que van en los RIPS.

---

# Configuración

## Encabezado, pie de página, logo y firma

Definen cómo se ven los documentos impresos: el encabezado y el pie de página de los informes, el logo de la institución y la firma.

**Dónde:** Configuración › Reportes › **Encabezado y Pie de Página**, **Logo** y **Firma**.

> En esta versión estos tres botones están visibles en el menú pero **no abren ninguna pantalla**. Para cambiar el encabezado, el pie de página o el logo de los informes, comuníquese con [soporte técnico](#soporte-tecnico).

La **firma de cada médico** sí se registra: está en [Cargos y empleados](#cargos-y-empleados), campo **Firma**.

## Usuarios, seguridad y privilegios

**Dónde:** Configuración › Sistema.

### Usuarios del sistema

Cuenta con la que cada empleado entra al SIM.
1. Pulse **Nuevo**.
2. Elija el **Empleado** (debe existir en [Cargos y empleados](#cargos-y-empleados)), escriba el **Usuario** y la **Contraseña**.
3. Pulse **Guardar**. El nombre de usuario no se puede repetir.
- Para cambiar la contraseña de un usuario: selecciónelo, **Editar**, escriba la nueva y **Guardar**.
- **Eliminar Usuario** lo **inactiva** (no se borra, para conservar el registro de lo que hizo).

### Seguridad: cambiar mi contraseña

Cada usuario puede cambiar su propia contraseña:
1. Escriba su **contraseña actual**.
2. Escriba la **nueva contraseña** y confírmela.
3. Pulse **Enviar**.

Use una contraseña que no comparta con nadie. Nunca entregue su contraseña: todo lo que se firme con su usuario queda a su nombre.

### Privilegios

Define qué opciones del menú ve cada empleado.
1. Seleccione el **empleado** en la lista.
2. Pulse **Editar Privilegios**.
3. Marque o desmarque las opciones, agrupadas como el menú: Archivo (órdenes de atención, estudios, contable, reportes), Administración (pacientes, contrataciones, talento humano, complementos), Configuración (sistemas) y Ayuda.
4. Pulse **Guardar**. Los cambios se aplican la próxima vez que el empleado inicie sesión.

> Dé a cada persona solo los privilegios que necesita. Las pantallas de Interoperabilidad, Usuarios, Privilegios y Auditoría deben quedar solo para administradores.

## Auditoría

Registra y aplica, con autorización, cambios sensibles: corregir el documento de un paciente o reabrir un estudio firmado. Cada cambio queda registrado con fecha, hora, usuario y concepto.

**Dónde:** Configuración › Sistema › **Auditoría**. Solo para administradores.

### Pestañas

| Pestaña | Para qué sirve |
|---|---|
| **Reportes de Auditoría** | Consulta todos los cambios registrados: fecha, hora, origen, concepto, quién lo solicitó y quién lo aprobó. Se puede imprimir o exportar a Excel o PDF |
| **Usuarios** | Corregir el **tipo** o el **número de identificación** de un paciente |
| **Estudios** | Desautorizar (reabrir) un estudio firmado para corregirlo |

### Corregir la identificación de un paciente

1. En **Usuarios**, busque y seleccione el paciente.
2. Elija el **Tipo de Id** correcto y escriba el **número de identificación** correcto.
3. Escriba el **Concepto** (por qué se corrige; obligatorio).
4. Pulse **Aplicar Cambios** y complete la autorización que pide el SIM.

### Reabrir un estudio firmado

1. En **Estudios**, filtre por año y seleccione el estudio.
2. Desmarque la **firma** del estudio.
3. Escriba el **Concepto** (obligatorio).
4. Pulse **Aplicar Cambios** y complete la autorización.

> Reabrir una atención firmada debe ser excepcional y estar justificado. La Resolución 3100 exige que la historia clínica no se altere: toda corrección debe quedar documentada con su concepto. Si la atención ya fue enviada a MinSalud, la corrección no modifica lo que se envió.

## Interoperabilidad con MinSalud (configuración)

Configura la conexión con el mecanismo de interoperabilidad de la historia clínica (IHCE) de MinSalud, por donde se envía el Resumen Digital de Atención (RDA). Solo para el administrador.

**Dónde:** Configuración › Sistema › **Interoperabilidad**.

### Ambientes

MinSalud tiene dos ambientes, cada uno con sus propias credenciales:

| Ambiente | Para qué |
|---|---|
| **Sandbox (pruebas)** | Pruebas de integración. Lo enviado aquí **no** queda reportado oficialmente |
| **Producción** | Envío oficial |

Con las opciones **Sandbox (pruebas)** y **Producción** se ve y se edita la configuración guardada de cada ambiente; las credenciales no se mezclan. Al lado se indica cuál ambiente está **en uso** para los envíos.

### Datos que se configuran

| Campo | Dónde se obtiene |
|---|---|
| **Tenant ID**, **Client ID**, **Client Secret** | Credenciales que entrega MinSalud (portal de llaves de la IHCE) |
| **Subscription Key** | Llave del API; es distinta para Sandbox y Producción |
| **URL de autorización** | Servicio de autenticación de MinSalud |
| **URL base de la API** | Sandbox: `https://sandbox.ihcecol.gov.co/ihce` · Producción: `https://www.ihcecol.gov.co/ihce` |
| **Scope (alcance)** | Lo indica MinSalud; es distinto para cada ambiente |
| **Código de habilitación (REPS)** y **NIT** | Datos del prestador. El NIT va **sin** dígito de verificación |

### Pasos

1. Elija el ambiente (**Sandbox (pruebas)** o **Producción**).
2. Escriba o revise los datos y pulse **Probar conexión**: el SIM verifica que MinSalud acepte las credenciales.
3. Pulse **Guardar**.
4. Para que los envíos usen este ambiente, pulse **Usar este ambiente para los envíos**. El SIM verifica las credenciales y pide confirmación.

La pestaña **Pruebas (sandbox)** envía datos de prueba; solo funciona cuando el ambiente en uso es Sandbox.

> Las credenciales son confidenciales: no las comparta por correo ni las escriba en documentos.

### Mensaje 403 "No tienes acceso a esta operación…"

Las credenciales son válidas, pero MinSalud todavía no habilitó la producción para la institución. No es un error del SIM: el delegado de la institución debe solicitar la habilitación a MinSalud. Mientras tanto, las atenciones se firman normalmente y los envíos quedan con error en el [Historial RDA](#historial-rda-envios-a-minsalud) para reenviarlos después.

## Historial RDA (envíos a MinSalud)

Cada vez que se firma una historia o un estudio, el SIM envía a MinSalud el **Resumen Digital de Atención (RDA)**, según la Resolución 1888 de 2025. Esta pantalla muestra si cada envío llegó bien y qué hacer si no.

**Dónde:** Configuración › Sistema › **Historial RDA**.

### Qué se ve

- **Arriba**, el ambiente en uso: **● PRODUCCIÓN** (envío oficial) o **● PRUEBAS (SANDBOX)**.
- **Cuatro tarjetas**: envíos en el periodo, aceptados por MinSalud, con error por resolver y errores ya corregidos.
- **Filtros**:
  - **Periodo**: hoy, últimos 7 días, últimos 30 días o todo.
  - **Mostrar**: todos, aceptados, con error por resolver o errores ya corregidos.
  - **Buscar**: paciente, documento u orden.
  - **Ambiente**: producción, pruebas o todos. Por defecto, el ambiente en uso. Lo enviado al ambiente de pruebas se conserva solo como soporte.
- **Detalle**: al seleccionar un envío se ven el paciente, la orden, la fecha, el ambiente, el resultado en lenguaje sencillo y **qué hacer**.

Cada atención genera dos envíos: **RDA-Paciente** (antecedentes del paciente) y **RDA-Consulta Externa** (la atención o el procedimiento).

### Botones

| Botón | Para qué |
|---|---|
| **Reenviar a MinSalud** | Vuelve a enviar un envío con error, después de corregir la causa. Solo para errores del ambiente en uso |
| **Copiar código MinSalud** | Copia el identificador que MinSalud asignó a un envío aceptado |
| **Ver respuesta técnica** | Muestra la respuesta completa de MinSalud, para soporte |

### Aviso al firmar

Al firmar, en la esquina de la pantalla aparece un aviso con el resultado del envío. Si dice error, la atención igual quedó firmada; revise el motivo aquí.

Los errores más comunes y su solución están en [Errores frecuentes](#errores-frecuentes-y-que-hacer).

---

# Ayuda y soporte

## Preguntas frecuentes

### Historia clínica y estudios

**Firmé una historia con un error, ¿cómo la corrijo?**
Una historia firmada no se puede modificar (Resolución 3100). Comuníquese con el administrador: la corrección se hace con autorización y queda registrada en [Auditoría](#auditoria).

**No me deja firmar la historia.**
Revise el aviso junto a la casilla **Firmar**: indica lo que falta (motivo, antecedentes o diagnóstico). Debe haber al menos un diagnóstico CIE-10. Ver [Historia clínica](#historia-clinica).

**El paciente no aparece en Pacientes por Atender.**
Debe tener una orden en estado PENDIENTE. Pulse **Actualizar Pacientes**; si sigue sin aparecer, revise la orden en [Consultar órdenes](#consultar-ordenes-y-estudios).

**¿Cómo agrego un diagnóstico?**
Con la **flecha roja hacia abajo** se agrega; la **flecha hacia arriba** lo quita. La historia debe estar guardada antes.

### Imágenes

**Sale "No encontró ninguna webcam".**
El capturador de video perdió la conexión. Revise el cable USB y vuelva a abrir la pantalla. Ver [Imágenes y video](#imagenes-y-video).

**¿Dónde quedan las fotos y los videos?**
Fotos en `C:\estudios\<número de orden>\`; videos en `C:\videos\`.

### Órdenes y facturación

**No puedo editar una orden.**
Solo se editan órdenes en estado PENDIENTE. Una orden atendida o cancelada no se modifica.

**El valor de la orden sale errado.**
El valor viene de la tarifa del contrato. Revise la tarifa en [Contratación](#contratacion-entidades-contratos-y-tarifas).

**¿Por qué una orden no aparece para facturar?**
Debe estar atendida y auditada. Ver [Auditoría de órdenes](#auditoria-de-ordenes).

### MinSalud (RDA)

**¿Qué pasa si falla el envío a MinSalud?**
La atención queda firmada igual. El envío queda en el [Historial RDA](#historial-rda-envios-a-minsalud) con el motivo y qué hacer; una vez corregida la causa, se reenvía con **Reenviar a MinSalud**.

**MinSalud dice que no encuentra al paciente o que el sexo no coincide.**
El documento o el sexo del paciente en el SIM no coincide con la Registraduría. Corríjalo en [Pacientes](#pacientes) y reenvíe.

### Usuario y contraseña

**Olvidé mi contraseña.**
El administrador puede asignarle una nueva en [Usuarios del sistema](#usuarios-seguridad-y-privilegios). Luego cámbiela usted en **Seguridad**.

**No veo una opción del menú.**
Su perfil no la tiene habilitada. Pídala al administrador (Privilegios).

### Versión

**¿Qué versión tengo?**
**Ayuda › Acerca de**, o en la parte superior de este manual.

## Errores frecuentes y qué hacer

### Envío a MinSalud (Historial RDA)

| Mensaje o causa | Qué significa | Qué hacer |
|---|---|---|
| **MPI-001** · "No se encuentra a dicho paciente…" | MinSalud no encuentra al paciente con ese tipo y número de documento | Verifique el documento con el paciente, corríjalo en [Pacientes](#pacientes) o [Auditoría](#auditoria) y pulse **Reenviar** |
| "El sexo biológico… no coincide" | El sexo registrado es distinto al de la Registraduría | Corrija el sexo del paciente y reenvíe |
| "…has incorrect display…" | La descripción del diagnóstico no es el texto oficial CIE-10 | El SIM la corrige y reintenta solo. Si vuelve a fallar, avise a soporte |
| Título de un capítulo CIE-10 (K580, K85X, M45X) | Error de la plataforma de MinSalud | No reenvíe; está reportado a MinSalud |
| CUPS no reconocido (error 6007) | MinSalud aún no acepta ese procedimiento | No reenvíe; se reenviará cuando MinSalud lo habilite |
| **403** · "No tienes acceso a esta operación…" | MinSalud no ha habilitado la producción para la institución | Avise al administrador (ver [Interoperabilidad](#interoperabilidad-con-minsalud-configuracion)) |
| "No fue posible obtener un token…" | Credenciales vencidas o incorrectas | Avise al administrador |
| "Sin configuración de interoperabilidad RDA" | No se pudo leer la configuración (problema pasajero de conexión) | Pulse **Reenviar**. Si se repite, avise a soporte |

### Generales

| Mensaje | Qué hacer |
|---|---|
| "Esta Ventana se encuentra abierta" | La pantalla ya está abierta: búsquela en **Cambiar ventana** |
| Error de conexión a la base de datos al abrir el SIM | Revise la red y que el servidor esté encendido. En [Soporte técnico](#soporte-tecnico) › **Ejecutar diagnóstico** puede comprobar la conexión |
| "Se ha perdido la conexión al intentar guardar…" | Revise la red y vuelva a guardar |
| "La orden está ocupada por otro usuario" | Otra persona la tiene abierta; espere o pídale que la cierre |
| "No encontró ninguna webcam" | Ver [Imágenes y video](#imagenes-y-video) |
| "Excepción no controlada…" | Tome una captura de pantalla con el mensaje completo (botón **Detalles**) y envíela a soporte |

## Soporte técnico

**Dónde:** Ayuda › **Soporte Técnico**, o el botón **Soporte técnico** de este manual.

### Contacto

| | |
|---|---|
| Empresa | Ados Software y Diseños S.A.S. · NIT 900.803.122-1 · Cartagena, Bolívar |
| Soporte | Lerkis Causado E. |
| Teléfono y WhatsApp | 318 031 8330 |
| Correo | lerkiscausado@gmail.com |

### La pantalla de soporte

| Sección | Para qué |
|---|---|
| **Contacto de soporte** | Botones **Escribir por WhatsApp** y **Preparar correo**, que abren el mensaje con la información del equipo ya escrita |
| **Información para el reporte** | Versión del SIM, licencia, usuario, equipo, Windows y conexión a la base de datos. Botón **Copiar** para pegarla en un mensaje. No incluye contraseñas |
| **Diagnóstico rápido** | Pulse **Ejecutar diagnóstico** para revisar: conexión a la base de datos, conexión con MinSalud (credenciales del ambiente en uso), cámara o capturador de video, y las carpetas `C:\estudios` y `C:\videos`. Cada punto sale en verde (bien) o en rojo (con el motivo) |

### Antes de escribir a soporte

1. Ejecute el **diagnóstico**: muchas veces indica la causa (red, cámara, carpeta).
2. Anote la **pantalla** donde ocurrió, la **orden o el paciente** y **qué estaba haciendo**.
3. Tome una **captura de pantalla** del mensaje, donde se vean la fecha y la hora. Si es un error de MinSalud, copie el texto de **Ver respuesta técnica** del [Historial RDA](#historial-rda-envios-a-minsalud).
4. Envíe todo con **Preparar correo** o **Escribir por WhatsApp**.

### Versión instalada

**Ayuda › Acerca de** muestra la versión, por ejemplo "Versión 6.0.0 · compilación 6.0.2612.1". Indíquela siempre al reportar un problema.

## Glosario

| Término | Significado |
|---|---|
| **CIE-10** | Clasificación Internacional de Enfermedades, décima revisión. Código de cada diagnóstico |
| **CUPS** | Clasificación Única de Procedimientos en Salud. Código de cada procedimiento o consulta |
| **Contrato** | Acuerdo con una entidad que define la tarifa y la vigencia |
| **Entidad** | Quien paga el servicio: EPS, aseguradora, empresa o particular |
| **Firma** | Cierre de una historia o estudio. Después de firmar no se puede modificar |
| **IHCE** | Interoperabilidad de la Historia Clínica Electrónica, mecanismo de MinSalud |
| **MPI** | Índice maestro de pacientes de MinSalud; valida que el paciente exista con ese documento |
| **Orden de atención** | Registro de los servicios que se le van a prestar al paciente |
| **RDA** | Resumen Digital de Atención: resumen de cada atención que se envía a MinSalud (Resolución 1888 de 2025) |
| **REPS** | Registro Especial de Prestadores de Servicios de Salud; da el código de habilitación |
| **Resolución 3100** | Norma que, entre otros, exige que la historia clínica no se altere después de firmada |
| **RETHUS** | Registro de talento humano en salud; valida al profesional |
| **RIPS** | Registros Individuales de Prestación de Servicios, que se reportan con la facturación |
| **Sandbox** | Ambiente de pruebas de MinSalud; lo enviado allí no queda reportado oficialmente |
| **Tarifa** | Lista de servicios con su valor |
