<!-- seccion: CONFIGURACIÓN | orden: 53 | pantallas: frmRDA -->
# Interoperabilidad con MinSalud (configuración)

Configura la conexión con el mecanismo de interoperabilidad de la historia clínica (IHCE) de MinSalud, por donde se envía el Resumen Digital de Atención (RDA). Solo para el administrador.

**Dónde:** Configuración › Sistema › **Interoperabilidad**.

## Ambientes

MinSalud tiene dos ambientes, cada uno con sus propias credenciales:

| Ambiente | Para qué |
|---|---|
| **Sandbox (pruebas)** | Pruebas de integración. Lo enviado aquí **no** queda reportado oficialmente |
| **Producción** | Envío oficial |

Con las opciones **Sandbox (pruebas)** y **Producción** se ve y se edita la configuración guardada de cada ambiente; las credenciales no se mezclan. Al lado se indica cuál ambiente está **en uso** para los envíos.

## Datos que se configuran

| Campo | Dónde se obtiene |
|---|---|
| **Tenant ID**, **Client ID**, **Client Secret** | Credenciales que entrega MinSalud (portal de llaves de la IHCE) |
| **Subscription Key** | Llave del API; es distinta para Sandbox y Producción |
| **URL de autorización** | Servicio de autenticación de MinSalud |
| **URL base de la API** | Sandbox: `https://sandbox.ihcecol.gov.co/ihce` · Producción: `https://www.ihcecol.gov.co/ihce` |
| **Scope (alcance)** | Lo indica MinSalud; es distinto para cada ambiente |
| **Código de habilitación (REPS)** y **NIT** | Datos del prestador. El NIT va **sin** dígito de verificación |

## Pasos

1. Elija el ambiente (**Sandbox (pruebas)** o **Producción**).
2. Escriba o revise los datos y pulse **Probar conexión**: el SIM verifica que MinSalud acepte las credenciales.
3. Pulse **Guardar**.
4. Para que los envíos usen este ambiente, pulse **Usar este ambiente para los envíos**. El SIM verifica las credenciales y pide confirmación.

La pestaña **Pruebas (sandbox)** envía datos de prueba; solo funciona cuando el ambiente en uso es Sandbox.

> Las credenciales son confidenciales: no las comparta por correo ni las escriba en documentos.

## Mensaje 403 "No tienes acceso a esta operación…"

Las credenciales son válidas, pero MinSalud todavía no habilitó la producción para la institución. No es un error del SIM: el delegado de la institución debe solicitar la habilitación a MinSalud. Mientras tanto, las atenciones se firman normalmente y los envíos quedan con error en el [Historial RDA](cap:54-historial-rda) para reenviarlos después.
