<!-- seccion: ADMINISTRACIÓN | orden: 32 | pantallas: FrmEntidades, frmSubEntidades, frmContratos, frmTarifas -->
# Contratación: entidades, contratos y tarifas

Estos datos definen **quién paga** cada atención y **cuánto vale**. Se configuran en este orden: tarifa → entidad → contrato → subentidad.

**Dónde:** Administración › Contratación.

## Tarifas

Una tarifa es la lista de servicios con su valor.

1. Pulse **Nuevo** y escriba el **Nombre Tarifa**.
2. Agregue cada servicio: **Código**, **Tipo Estudio**, **Código CUPS**, **Tipo Atención** y **Valor** (todos obligatorios), y pulse agregar.
3. Pulse **Guardar**. Una tarifa no puede quedar sin servicios.
- Para modificar: seleccione la tarifa, **Abrir**, cambie y **Guardar**.
- Una tarifa que está asignada a un contrato no se puede inactivar.

## Entidades

Las EPS, aseguradoras, empresas o particulares que pagan los servicios.
- **Nuevo** → **Código** (obligatorio, único), **Nombre** (obligatorio), **NIT** y **Dirección** → **Guardar**.

## Contratos

El acuerdo con una entidad: vigencia y tarifa.
1. **Nuevo** → escriba **Nombre** y **Número**.
2. Elija la **Entidad**, la **Tarifa**, el **Tipo de Contrato** y la **Empresa o Licencia**.
3. Registre **Fecha de Inicio** y **Fecha Final** (obligatorias; la final no puede ser anterior a la inicial), **Valor Convenio**, **Contacto**, **Teléfono**, **Correo** y **Observaciones**.
4. **Guardar**.

## Subentidades

Divisiones de un contrato (por ejemplo, un plan o un programa de la EPS).
- **Nuevo** → **Nombre** y **Contrato** (obligatorios) → **Guardar**.

> El valor que se cobra en cada orden sale de la tarifa del contrato elegido. Si un valor sale errado en la orden, revise la tarifa.
