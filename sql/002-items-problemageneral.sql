-- Problema general elegido por el cliente en cada ítem del reclamo web.
-- Nullable: los ítems existentes quedan en NULL. Sin FK: igual que la columna "problema", la validación queda del lado de la API/cliente.
ALTER TABLE web.items_reclamowebzendesk
    ADD COLUMN IF NOT EXISTS problemageneral_id uuid NULL;
