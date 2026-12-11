<!-- seccion: ARCHIVO | orden: 21 | pantallas: frmEndoscopiaGL, frmEndoscopia -->
# Endoscopia

Informe de los estudios endoscópicos: endoscopia digestiva alta, colonoscopia y rectoscopia.

**Dónde:** Archivo › Estudios › **Endoscopia**.

## Abrir el estudio

1. En **Pacientes por Atender** seleccione el paciente. Con **Seleccionar Mes** puede ver los pacientes de otro mes; **Actualizar Pacientes** refresca la lista.
2. Pulse **Nueva Historia**. En **Estudios Anteriores** puede revisar estudios previos del paciente con **Vista Previa Estudios Anteriores**.

## Diligenciar

Las pestañas del informe cambian según el estudio:

| Estudio | Pestañas |
|---|---|
| Endoscopia | Esófago, Estómago, Duodeno |
| Colonoscopia | Inspección, Tacto, Colonoscopia |
| Rectoscopia | Inspección, Tacto, Rectoscopia |

Además se registran: **Médico que Solicita**, **Indicación**, **Descripción**, **Diagnóstico** (texto), **Diagnóstico CIE10**, **Equipo**, **Anestesiólogo**, **Medicación Administrada**, **Procedimientos Terapéuticos** y **Toma de Biopsia** (si es SÍ, describa la biopsia).

### Plantillas

Para no escribir desde cero, elija una **Plantilla** y pulse **Aplicar Plantilla a Informe**. La plantilla **reemplaza** lo que ya esté escrito en el informe. Las plantillas se crean en [Plantillas](cap:34-plantillas).

### Imágenes del informe

Pulse **Seleccionar Imágenes Capturadas** para elegir las fotos que salen en el informe impreso. Las fotos se toman en [Imágenes y video](cap:22-imagenes-video).

## Guardar y firmar

1. Pulse **Guardar Historia**.
2. El SIM pregunta **"¿Desea firmar el estudio? Si continúa no se podrán hacer cambios"**. Si responde **Sí**, el estudio queda firmado y se envía a MinSalud el RDA del procedimiento.
3. El SIM pregunta si desea imprimir el estudio.

Para firmar son obligatorios: médico que solicita, indicación, descripción, los campos del estudio, diagnóstico (texto y código CIE-10), equipo y, si se tomó biopsia, su descripción.

| Mensaje | Qué hacer |
|---|---|
| "El campo … es obligatorio" / "No ha seleccionado el equipo" | Complete el dato indicado |
| "Realizó una descripción en Toma de Biopsia, debe seleccionar SI…" | Marque SÍ en Toma de Biopsia o borre la descripción |
| "Se ha perdido la conexión al intentar guardar el Estudio" | Revise la red y pulse Guardar de nuevo |

> Mientras MinSalud no habilite algunos códigos CUPS de endoscopia, estos envíos pueden aparecer con error en el [Historial RDA](cap:54-historial-rda). No es una falla del SIM.
