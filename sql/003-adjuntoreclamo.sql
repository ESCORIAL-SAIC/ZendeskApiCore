-- Adjuntos (jpg/png/pdf) de reclamos web. El archivo vive en disco; acá solo la metadata.
-- ruta: nombre generado por el servidor (guid + extensión), relativo a la carpeta Adjuntos:Ruta.
CREATE TABLE IF NOT EXISTS web.adjuntoreclamo (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    reclamo_id integer NOT NULL,
    nombre_original varchar(255) NOT NULL,
    ruta varchar(500) NOT NULL,
    mime varchar(100) NOT NULL,
    tamano bigint NOT NULL,
    fecha timestamp NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_adjuntoreclamo_reclamo_id ON web.adjuntoreclamo (reclamo_id);
