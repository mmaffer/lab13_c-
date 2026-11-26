-- ============================================================
-- Veterinaria - Script PostgreSQL (estructura + datos de ejemplo)
-- Ejecutar:  psql -U postgres -h localhost -f db/veterinaria.sql
-- Si la base ya existe, borrala antes:  DROP DATABASE veterinaria;
-- ============================================================
\encoding UTF8

CREATE DATABASE veterinaria;
\connect veterinaria

\ir tablas.sql

-- ---------------- S14: usuarios y roles (autenticacion JWT) ----------------
\ir usuarios.sql
