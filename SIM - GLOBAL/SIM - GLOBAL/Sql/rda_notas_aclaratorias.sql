-- ============================================================================
-- Notas aclaratorias de historias firmadas (Res. 3100) y su envío a MinSalud
-- (operación IHCE POST /Composition/{id}/$enviar-nota-aclaratoria).
-- IDEMPOTENTE: se puede ejecutar varias veces. NO borra datos.
-- Requiere: resolucion3100_inalterabilidad_historia.sql (tabla historia_clinica_adendas)
--           y rda_paso_produccion.sql (columnas ambiente / bundle_enviado de rda_envios).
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

-- 1) Datos de la nota
CALL rda_add_col('historia_clinica_adendas', 'motivo',
    'VARCHAR(250) NULL COMMENT ''Motivo de la nota aclaratoria'' AFTER id_usuario');
CALL rda_add_col('historia_clinica_adendas', 'rda_estado',
    'VARCHAR(20) NULL COMMENT ''Envío a MinSalud: PENDIENTE, ENVIADA, ERROR'' AFTER texto');
CALL rda_add_col('historia_clinica_adendas', 'rda_fecha',
    'DATETIME NULL COMMENT ''Fecha del último intento de envío a MinSalud'' AFTER rda_estado');

-- 2) Enlace del envío con la nota (rda_envios.tipo_documento = ''RDA-NOTA-ACLARATORIA'')
CALL rda_add_col('rda_envios', 'id_referencia',
    'INT NULL COMMENT ''Id del registro de origen (p. ej. historia_clinica_adendas.id para notas aclaratorias)''');

DROP PROCEDURE IF EXISTS rda_add_col;

-- ── Verificación: deben salir 4 filas ────────────────────────────────────────
SELECT TABLE_NAME, COLUMN_NAME, COLUMN_TYPE
  FROM INFORMATION_SCHEMA.COLUMNS
 WHERE TABLE_SCHEMA = DATABASE()
   AND ((TABLE_NAME = 'historia_clinica_adendas' AND COLUMN_NAME IN ('motivo', 'rda_estado', 'rda_fecha'))
     OR (TABLE_NAME = 'rda_envios' AND COLUMN_NAME = 'id_referencia'));
