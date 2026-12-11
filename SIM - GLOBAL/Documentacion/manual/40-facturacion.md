<!-- seccion: CONTABLE | orden: 40 | pantallas: frmFacturas -->
# Facturación

Genera las facturas de las órdenes auditadas, imprime los soportes y genera los RIPS.

**Dónde:** Contable › Facturación › **Factura**.

## Facturar servicios (por entidad)

1. Primero las órdenes deben estar auditadas (ver [Auditoría de órdenes](cap:12-auditoria-ordenes)).
2. Pulse **Nueva Factura** y elija el **Cliente o Entidad** y el **Contrato**.
3. En **Ordenes Auditadas** aparecen las órdenes pendientes por facturar. Páselas a **Órdenes a Facturar** con **Agregar Orden** o **Agregar Todas las Órdenes** (y devuélvalas con **Eliminar Orden** / **Eliminar Todas las Órdenes**).
4. Revise **Fecha Expedición**, **Fecha Vencimiento** y el **Número de Factura** (obligatorios; el número no se puede repetir), las **Observaciones** y los totales: subtotal, descuento, IVA y total.
5. Pulse **Guardar Factura**. El SIM pregunta si desea imprimirla.

## Facturar productos o por concepto

- **Facturar Productos**: elija el cliente, agregue productos con cantidad y valor unitario (no puede superar la existencia en inventario), registre la forma y el medio de pago, y guarde.
- **Factura con Concepto**: factura un concepto libre (obligatorio) con su valor.

## Consultar, imprimir y anular

- **Facturas Generadas** lista las facturas; seleccione una para ver su **Detalle**.
- **Imprimir**: Factura Resumida, Factura Detallada o **Relación de la Factura** (listado de órdenes incluidas).
- **Anular Factura**: pide confirmación. No se puede anular una factura con recibos de caja asociados.

## RIPS

En la pestaña **Rips** agregue las facturas a reportar (**Agregar Factura RIPS** o **Agregar Todas**) y genere los archivos:
- **Rips JSON**: el formato vigente del Ministerio.
- Archivos planos: formato anterior.
- **Exportar Excel**: listado de apoyo.

El SIM avisa "Archivo creado correctamente" o el error al crear el archivo.

> Revise que los pacientes, CUPS, diagnósticos y autorizaciones estén correctos en la orden antes de facturar: son los datos que van en los RIPS.
