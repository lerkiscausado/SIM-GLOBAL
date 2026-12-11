<!-- seccion: ADMINISTRACIÓN | orden: 30 | pantallas: frmUsuarios -->
# Pacientes

Registro de los datos de los pacientes (en el SIM se llaman "usuarios").

**Dónde:** Administración › Terceros › **Pacientes**. También se abre desde **Registro de Usuarios** en Órdenes y Agenda.

## Registrar un paciente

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

## Buscar y editar

- Use la lista para buscar por identificación o nombre. Con clic derecho: **Actualizar Listado** o **Mostrar Todos los Registros**.
- Seleccione el paciente, pulse **Editar**, haga los cambios y pulse **Guardar**.

| Mensaje | Qué hacer |
|---|---|
| "Ya existe un usuario registrado con este número" | El paciente ya existe: búsquelo y edítelo |
| "El correo electrónico ingresado está errado" | Corrija el correo |

> Para corregir el documento de un paciente que ya tiene atenciones firmadas, use [Auditoría](cap:52-auditoria): el cambio queda registrado con su concepto.
