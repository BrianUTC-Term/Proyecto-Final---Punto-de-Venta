-- Migración de precios a colones costarricenses.
-- Ejecutar una vez sobre la base de datos pos_techstore existente.
-- Los valores originales del catálogo están expresados en unidades base.

USE pos_techstore;

UPDATE productos
SET precio = ROUND(precio * 450, 2)
WHERE precio <= 2000;
