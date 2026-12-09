# Conexión a la base de datos — AlertaQuebrada

Guía para el equipo. La base PostgreSQL corre en el host accesible por **Tailscale**.

## Datos de conexión

| Parámetro | Valor |
|---|---|
| Host (Tailscale) | `100.104.24.27` |
| Puerto | `5432` |
| Base de datos | `alertaquebrada` |
| Usuario | `alerta_user` |
| Contraseña | `AlertaQuebrada2026!` |

> Requisito: estar conectado a la red Tailscale. El host `100.104.24.27` no es accesible desde Internet abierta.

## Cadenas de conexión

### .NET — Npgsql (Diana)

```text
Host=100.104.24.27;Port=5432;Database=alertaquebrada;Username=alerta_user;Password=AlertaQuebrada2026!;
```

`appsettings.json`:

```json
{
  "ConnectionStrings": {
    "AlertaQuebrada": "Host=100.104.24.27;Port=5432;Database=alertaquebrada;Username=alerta_user;Password=AlertaQuebrada2026!;"
  }
}
```

EF Core (`UseNpgsql`):

```csharp
optionsBuilder.UseNpgsql(
    "Host=100.104.24.27;Port=5432;Database=alertaquebrada;Username=alerta_user;Password=AlertaQuebrada2026!;");
```

### Python — SQLAlchemy (Andrés y el Bot)

```python
DATABASE_URL = (
    "postgresql+psycopg2://alerta_user:AlertaQuebrada2026%21"
    "@100.104.24.27:5432/alertaquebrada"
)
```

> Nota: el `!` de la contraseña va codificado como `%21` dentro de la URL.

```python
from sqlalchemy import create_engine

engine = create_engine(DATABASE_URL, pool_pre_ping=True)
```

### Python — psycopg2 (conexión directa)

```python
import psycopg2

conn = psycopg2.connect(
    host="100.104.24.27",
    port=5432,
    dbname="alertaquebrada",
    user="alerta_user",
    password="AlertaQuebrada2026!",
)
```

## Resumen de tablas

| Tabla | Contenido | Escribe | Lee |
|---|---|---|---|
| `quebradas` | Catálogo de quebradas, coordenadas y umbrales de riesgo | API / Administración (Diana) | Todos los módulos |
| `lecturas_riesgo` | Lecturas de precipitación y nivel de riesgo calculado | Ingesta / API (Diana) | Bot (para decidir alertas), dashboard |
| `reportes_ciudadanos` | Reportes enviados por ciudadanos vía WhatsApp | Bot (Elian) | API / dashboard |
| `alertas` | Alertas generadas y su estado de envío por WhatsApp | Bot (Elian) | API / dashboard |
| `suscriptores` | Teléfonos suscritos a las alertas por quebrada | Bot (Elian) | API / dashboard |

## Inicialización del esquema

El esquema y los datos semilla están en [`db/init.sql`](db/init.sql). Es idempotente y puede ejecutarse con:

```bash
psql "host=100.104.24.27 port=5432 dbname=alertaquebrada user=alerta_user password=AlertaQuebrada2026!" \
  -f bot/db/init.sql
```
