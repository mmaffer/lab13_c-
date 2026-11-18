-- ============================================================
-- Veterinaria - Laboratorio S14: tabla de usuarios (autenticacion JWT)
-- Sobre una base existente:  psql -U postgres -h localhost -d veterinaria -f db/usuarios.sql
-- En una instalacion nueva se ejecuta solo desde db/veterinaria.sql (\ir usuarios.sql).
-- ============================================================
\encoding UTF8

-- Correo unico, la clave se guarda solo como hash BCrypt y el rol lo asigna el servidor.
CREATE TABLE usuario (
    id_usuario      integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    correo          varchar(100) NOT NULL UNIQUE,
    clave_hash      varchar(100) NOT NULL,
    rol             varchar(20)  NOT NULL DEFAULT 'Asistente'
        CHECK (rol IN ('Asistente', 'Recepcionista', 'Veterinario')),
    fecha_registro  timestamp    NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ---------------- Un usuario de prueba por rol ----------------
-- Los hashes son BCrypt (costo 11) de las claves de prueba indicadas; ninguna clave se guarda en texto.
--   asistente@veterinaria.pe    -> Asistente2026!
--   recepcion@veterinaria.pe    -> Recepcion2026!
--   veterinario@veterinaria.pe  -> Veterinario2026!
-- Procedimiento usado: registrar el usuario por POST api/auth/registro (el servidor le pone el rol Asistente)
-- y luego subirle el rol con un UPDATE, por ejemplo:
--   UPDATE usuario SET rol = 'Veterinario' WHERE correo = 'veterinario@veterinaria.pe';
INSERT INTO usuario (correo, clave_hash, rol) VALUES
 ('asistente@veterinaria.pe',   '$2a$11$kKX9VH8PazXSRlQaVFrXdeSEpGRf6cKolr8hir1jX/zB5w6RIv1Oa', 'Asistente'),
 ('recepcion@veterinaria.pe',   '$2a$11$Ku.bbnFf6y6rpp60eR3jY.ILDgs4mD2wNrI9.ZVbjmtTcjc.nCbTu', 'Recepcionista'),
 ('veterinario@veterinaria.pe', '$2a$11$B/rP2G.yB0WuZ1jaq7oJXuFb0EMA0cJgs15XgC0bl6ulyWFGxJtSC', 'Veterinario');
