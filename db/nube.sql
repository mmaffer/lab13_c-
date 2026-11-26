-- ============================================================
-- Veterinaria - Laboratorio S15: script para la base PostgreSQL en la nube (Neon).
-- La base ya existe (neondb), por eso NO hace CREATE DATABASE.
-- Ejecutar desde la raiz del repo (la URL de conexion se copia del panel de Neon, no se guarda aqui):
--   & "C:\Program Files\PostgreSQL\18\bin\psql.exe" "<URL de Neon>" -f db/nube.sql
-- ============================================================
\ir tablas.sql
\ir usuarios.sql
