-- =====================================================================
-- AlertaQuebrada - Esquema de base de datos PostgreSQL
-- Módulo: Bot de alertas y reportes ciudadanos / BD / Deploy
-- Responsable: Elian Zambrano
-- Idempotente: puede ejecutarse varias veces sin error.
-- =====================================================================

-- 1. Catálogo de quebradas monitoreadas
CREATE TABLE IF NOT EXISTS quebradas (
    id               SERIAL PRIMARY KEY,
    nombre           VARCHAR(100) UNIQUE NOT NULL,
    sector           VARCHAR(100),
    latitud          DOUBLE PRECISION,
    longitud         DOUBLE PRECISION,
    umbral_amarillo  DOUBLE PRECISION DEFAULT 20.0,
    umbral_rojo      DOUBLE PRECISION DEFAULT 50.0,
    created_at       TIMESTAMP DEFAULT NOW()
);

-- 2. Lecturas de riesgo (precipitación / nivel calculado)
CREATE TABLE IF NOT EXISTS lecturas_riesgo (
    id                SERIAL PRIMARY KEY,
    quebrada_id       INT REFERENCES quebradas(id) ON DELETE CASCADE,
    precipitacion_mm  DOUBLE PRECISION NOT NULL,
    nivel_riesgo      VARCHAR(20) NOT NULL,
    fuente            VARCHAR(50),
    created_at        TIMESTAMP DEFAULT NOW()
);

-- 3. Reportes enviados por la ciudadanía (bot de WhatsApp)
CREATE TABLE IF NOT EXISTS reportes_ciudadanos (
    id           SERIAL PRIMARY KEY,
    quebrada_id  INT REFERENCES quebradas(id) ON DELETE SET NULL,
    telefono     VARCHAR(30) NOT NULL,
    descripcion  TEXT NOT NULL,
    foto_url     TEXT,
    latitud      DOUBLE PRECISION,
    longitud     DOUBLE PRECISION,
    created_at   TIMESTAMP DEFAULT NOW()
);

-- 4. Alertas generadas y enviadas por WhatsApp
CREATE TABLE IF NOT EXISTS alertas (
    id                SERIAL PRIMARY KEY,
    quebrada_id       INT REFERENCES quebradas(id) ON DELETE CASCADE,
    nivel_riesgo      VARCHAR(20) NOT NULL,
    mensaje_ia        TEXT NOT NULL,
    enviada_whatsapp  BOOLEAN DEFAULT FALSE,
    created_at        TIMESTAMP DEFAULT NOW()
);

-- 5. Suscriptores del bot de alertas
CREATE TABLE IF NOT EXISTS suscriptores (
    id           SERIAL PRIMARY KEY,
    telefono     VARCHAR(30) UNIQUE NOT NULL,
    nombre       VARCHAR(100),
    quebrada_id  INT REFERENCES quebradas(id) ON DELETE SET NULL,
    activo       BOOLEAN DEFAULT TRUE,
    created_at   TIMESTAMP DEFAULT NOW()
);

-- Índices de apoyo para consultas frecuentes
CREATE INDEX IF NOT EXISTS idx_lecturas_quebrada_created
    ON lecturas_riesgo (quebrada_id, created_at DESC);
CREATE INDEX IF NOT EXISTS idx_alertas_quebrada_created
    ON alertas (quebrada_id, created_at DESC);
CREATE INDEX IF NOT EXISTS idx_reportes_quebrada_created
    ON reportes_ciudadanos (quebrada_id, created_at DESC);

-- =====================================================================
-- Datos semilla: quebradas de Santo Domingo
-- =====================================================================
INSERT INTO quebradas (nombre, sector, latitud, longitud)
VALUES
    ('Quebrada Pove',    'El Pove',    -0.253000, -79.169000),
    ('Quebrada Code',    'El Code',    -0.245500, -79.178500),
    ('Quebrada Pupusá',  'Pupusá',     -0.260200, -79.162300),
    ('Quebrada San Pedro','San Pedro', -0.238900, -79.184100)
ON CONFLICT (nombre) DO NOTHING;

-- =====================================================================
-- Datos semilla: 2 lecturas iniciales de prueba
-- (guardadas con NOT EXISTS porque no hay clave única natural)
-- =====================================================================
INSERT INTO lecturas_riesgo (quebrada_id, precipitacion_mm, nivel_riesgo, fuente)
SELECT q.id, 12.5, 'amarillo', 'seed'
FROM quebradas q
WHERE q.nombre = 'Quebrada Pove'
  AND NOT EXISTS (
      SELECT 1 FROM lecturas_riesgo l
      WHERE l.quebrada_id = q.id AND l.fuente = 'seed' AND l.precipitacion_mm = 12.5
  );

INSERT INTO lecturas_riesgo (quebrada_id, precipitacion_mm, nivel_riesgo, fuente)
SELECT q.id, 55.0, 'rojo', 'seed'
FROM quebradas q
WHERE q.nombre = 'Quebrada Code'
  AND NOT EXISTS (
      SELECT 1 FROM lecturas_riesgo l
      WHERE l.quebrada_id = q.id AND l.fuente = 'seed' AND l.precipitacion_mm = 55.0
  );
