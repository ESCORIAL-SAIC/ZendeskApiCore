-- Relación N a N entre los problemas generales (web.problemageneral) y los problemas internos de Calipso.
-- problema_id: id de la vista web.api_zendeskreclamosweb_problemas (de Calipso). Una vista no admite FK, así que ese lado no se valida en la base.
-- La carga Calipso/sistemas; la API no la lee ni la escribe. Calipso la usa con un JOIN desde
-- items_reclamowebzendesk.problemageneral_id para hallar las fallas internas candidatas.
-- Script aditivo: se puede correr más de una vez sin efectos.
CREATE TABLE IF NOT EXISTS web.problemageneral_problema (
    problemageneral_id uuid NOT NULL REFERENCES web.problemageneral(id),
    problema_id        uuid NOT NULL,
    PRIMARY KEY (problemageneral_id, problema_id)
);

CREATE INDEX IF NOT EXISTS ix_problemageneral_problema_problema_id ON web.problemageneral_problema (problema_id);
