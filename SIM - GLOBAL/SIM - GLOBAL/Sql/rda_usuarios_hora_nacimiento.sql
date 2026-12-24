-- ============================================================================
-- Hora de nacimiento del paciente (PatientRDA: _birthDate / ExtensionBirthTime).
-- MinSalud (sesión de visto bueno del 2026-12-22): si no se conoce, se envía y
-- se guarda el valor por defecto 00:00:00. Los pacientes existentes quedan con
-- ese valor; no hay que actualizarlos.
-- IDEMPOTENTE: se puede ejecutar varias veces. NO borra datos.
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

CALL rda_add_col('usuarios', 'hora_nacimiento',
    'TIME NOT NULL DEFAULT ''00:00:00'' COMMENT ''Hora de nacimiento (RDA). 00:00:00 si no se conoce''');
-- Va AL FINAL de la tabla a propósito: DUsuarios.Cargar y otras consultas leen usuarios
-- con SELECT * por posición de columna; una columna en medio correría todos los datos.

DROP PROCEDURE IF EXISTS rda_add_col;

-- Verificación: debe salir 1 fila
SELECT COLUMN_NAME, COLUMN_TYPE, COLUMN_DEFAULT
  FROM INFORMATION_SCHEMA.COLUMNS
 WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'usuarios' AND COLUMN_NAME = 'hora_nacimiento';
