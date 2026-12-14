-- ============================================================================
-- RDA · Preparación para PRODUCCIÓN (IDEMPOTENTE)
-- Requiere: rda_migracion_consolidada_idempotente.sql (o GASTROCARIBE_instalacion_completa_bd.sql, que ya lo incluye)
-- Ejecutar ANTES de instalar el ejecutable que trae la selección de ambiente.
-- Se puede correr varias veces sin error. NO borra datos.
--
-- Qué hace:
--   1. config_interop_api.scope        -> scope OAuth2 por ambiente (antes fijo en el código).
--   2. rda_envios.ambiente             -> a qué ambiente fue cada envío (SANDBOX / PRODUCCION).
--   3. rda_envios.bundle_enviado       -> Bundle FHIR enviado, para diagnosticar rechazos.
--   4. Marca TODO lo enviado hasta hoy como SANDBOX (queda como soporte, no se reenvía)
--      y crea un disparador que marca cada envío nuevo con el ambiente activo.
--   5. Deja el scope actual del sandbox en la fila de SANDBOX (el comportamiento no cambia).
--
-- NO crea la fila de PRODUCCIÓN ni escribe credenciales: eso se hace en el SIM,
-- Configuración > Sistema > Interoperabilidad, eligiendo "Producción".
-- ============================================================================

DROP PROCEDURE IF EXISTS rda_add_col;
DELIMITER $$
CREATE PROCEDURE rda_add_col(IN p_tabla VARCHAR(64), IN p_col VARCHAR(64), IN p_def TEXT)
BEGIN
    IF (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = p_tabla AND COLUMN_NAME = p_col) = 0 THEN
        SET @rda_sql = CONCAT('ALTER TABLE `', p_tabla, '` ADD COLUMN `', p_col, '` ', p_def);
        PREPARE s FROM @rda_sql; EXECUTE s; DEALLOCATE PREPARE s;
    END IF;
END$$
DELIMITER ;

DROP PROCEDURE IF EXISTS rda_add_idx;
DELIMITER $$
CREATE PROCEDURE rda_add_idx(IN p_tabla VARCHAR(64), IN p_idx VARCHAR(64), IN p_cols VARCHAR(255))
BEGIN
    IF (SELECT COUNT(*) FROM INFORMATION_SCHEMA.STATISTICS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = p_tabla AND INDEX_NAME = p_idx) = 0 THEN
        SET @rda_sql = CONCAT('ALTER TABLE `', p_tabla, '` ADD INDEX `', p_idx, '` (', p_cols, ')');
        PREPARE s FROM @rda_sql; EXECUTE s; DEALLOCATE PREPARE s;
    END IF;
END$$
DELIMITER ;

-- 1) Scope por ambiente --------------------------------------------------------
CALL rda_add_col('config_interop_api', 'scope',
    'VARCHAR(255) NULL COMMENT ''Scope OAuth2 de la API de MinSalud (api://<id>/.default). Vacio = scope del sandbox'' AFTER nit_prestador');

-- 2) y 3) Ambiente y Bundle de cada envío ---------------------------------------
CALL rda_add_col('rda_envios', 'ambiente',
    'VARCHAR(20) NULL COMMENT ''SANDBOX o PRODUCCION: ambiente activo al momento del envio''');
CALL rda_add_col('rda_envios', 'bundle_enviado',
    'MEDIUMTEXT NULL COMMENT ''Bundle FHIR enviado (para diagnostico de rechazos)''');
CALL rda_add_idx('rda_envios', 'idx_rda_envios_ambiente', 'ambiente, fecha_envio');

-- 4) Todo lo enviado hasta ahora fue al SANDBOX --------------------------------
UPDATE rda_envios SET ambiente = 'SANDBOX' WHERE ambiente IS NULL;

-- 5) Normalizar la(s) fila(s) de configuración existentes ----------------------
UPDATE config_interop_api SET ambiente = 'SANDBOX'
 WHERE ambiente IS NULL OR ambiente = '' OR UPPER(ambiente) NOT LIKE 'PROD%';
UPDATE config_interop_api
   SET scope = 'api://ca9a5155-3135-4e44-a644-b92175eb4d21/.default'
 WHERE ambiente = 'SANDBOX' AND (scope IS NULL OR scope = '');

-- Si quedó más de una fila activa, se deja activa solo la más reciente.
UPDATE config_interop_api c
  JOIN (SELECT MAX(id) AS id_activo FROM config_interop_api WHERE estado = 1) x
   SET c.estado = CASE WHEN c.id = x.id_activo THEN 1 ELSE 0 END
 WHERE x.id_activo IS NOT NULL;

DROP PROCEDURE IF EXISTS rda_add_col;
DROP PROCEDURE IF EXISTS rda_add_idx;

-- 6) Disparador (va al final: si el usuario de la BD no tiene permiso TRIGGER, todo lo
--    anterior ya quedó aplicado; en ese caso pedir el permiso y correr solo este bloque):
--    todo envío nuevo queda marcado con el ambiente ACTIVO, aunque lo
--     registre un equipo que todavía tenga el ejecutable anterior (que no envía ambiente).
DROP TRIGGER IF EXISTS trg_rda_envios_ambiente;
DELIMITER $$
CREATE TRIGGER trg_rda_envios_ambiente BEFORE INSERT ON rda_envios
FOR EACH ROW
BEGIN
    IF NEW.ambiente IS NULL OR NEW.ambiente = '' THEN
        SET NEW.ambiente = IFNULL((SELECT c.ambiente FROM config_interop_api c
                                   ORDER BY c.estado DESC, c.fecha_actualizacion DESC, c.id DESC LIMIT 1), 'SANDBOX');
    END IF;
END$$
DELIMITER ;

-- ── Verificación ─────────────────────────────────────────────────────────────
-- Disparador creado (debe salir 1 fila)
SELECT TRIGGER_NAME FROM INFORMATION_SCHEMA.TRIGGERS
 WHERE TRIGGER_SCHEMA = DATABASE() AND TRIGGER_NAME = 'trg_rda_envios_ambiente';

-- Debe mostrar 3 columnas: scope, ambiente, bundle_enviado
SELECT TABLE_NAME, COLUMN_NAME, COLUMN_TYPE
  FROM INFORMATION_SCHEMA.COLUMNS
 WHERE TABLE_SCHEMA = DATABASE()
   AND ((TABLE_NAME = 'config_interop_api' AND COLUMN_NAME = 'scope')
     OR (TABLE_NAME = 'rda_envios' AND COLUMN_NAME IN ('ambiente', 'bundle_enviado')));

-- Envíos por ambiente (antes de activar producción todo debe decir SANDBOX)
SELECT ambiente, COUNT(*) AS envios, SUM(exitoso) AS aceptados FROM rda_envios GROUP BY ambiente;

-- Configuraciones (sin credenciales): debe haber UNA sola con estado = 1
SELECT id, ambiente, estado, url_base_api, codigo_prestador_reps, nit_prestador,
       IF(scope IS NULL OR scope = '', '(vacío)', 'configurado') AS scope
  FROM config_interop_api;
