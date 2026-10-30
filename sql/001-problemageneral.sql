-- Problemas generales que elige el cliente web al cargar un reclamo.
-- Script aditivo: se puede correr más de una vez sin efectos.
CREATE TABLE IF NOT EXISTS web.problemageneral (
    id uuid NOT NULL PRIMARY KEY,
    codigo varchar(20) NOT NULL UNIQUE,
    nombre varchar(120) NOT NULL
);

-- UUID fijos para que sean iguales en todos los ambientes.
INSERT INTO web.problemageneral (id, codigo, nombre) VALUES
    ('6f1c2a10-0001-4c3e-9a51-000000000001', 'PG-01', 'No enciende'),
    ('6f1c2a10-0002-4c3e-9a51-000000000002', 'PG-02', 'Se apaga solo'),
    ('6f1c2a10-0003-4c3e-9a51-000000000003', 'PG-03', 'Pérdida de gas'),
    ('6f1c2a10-0004-4c3e-9a51-000000000004', 'PG-04', 'Pérdida de agua'),
    ('6f1c2a10-0005-4c3e-9a51-000000000005', 'PG-05', 'No calienta / temperatura incorrecta / no se apaga'),
    ('6f1c2a10-0006-4c3e-9a51-000000000006', 'PG-06', 'Piezas rotas / sueltas / mal fijadas'),
    ('6f1c2a10-0007-4c3e-9a51-000000000007', 'PG-07', 'Puerta / vidrio'),
    ('6f1c2a10-0008-4c3e-9a51-000000000008', 'PG-08', 'Descarga eléctrica'),
    ('6f1c2a10-0009-4c3e-9a51-000000000009', 'PG-09', 'Defecto estético')
ON CONFLICT (id) DO NOTHING;
