-- ============================================================================
-- PDF de la atención que se envía en el RDA (sección "Documentos de soporte").
-- Al firmar la historia el SIM genera el PDF real del reporte de la historia y lo
-- guarda aquí; el RDA-Consulta Externa lo toma de esta tabla, también al reenviar.
-- IDEMPOTENTE: se puede ejecutar varias veces. NO borra datos.
-- ============================================================================

CREATE TABLE IF NOT EXISTS rda_documentos (
    id               INT NOT NULL AUTO_INCREMENT,
    id_orden         INT NOT NULL,
    id_detalle_orden INT NULL,
    tipo             VARCHAR(30) NOT NULL DEFAULT 'HISTORIA' COMMENT 'HISTORIA (reporte historia_clinica.rpt)',
    pdf              LONGBLOB NOT NULL,
    tamano           INT NULL COMMENT 'Bytes del PDF',
    id_empleado      INT NULL COMMENT 'Especialista que firmó',
    fecha            DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (id),
    KEY idx_rda_documentos_orden (id_orden, id_detalle_orden)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4
  COMMENT='PDF de la atención enviado a MinSalud en el RDA';

-- Verificación: debe salir 1 fila
SELECT TABLE_NAME, ENGINE FROM INFORMATION_SCHEMA.TABLES
 WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'rda_documentos';
