using AlertaQuebrada.Api.Models;

namespace AlertaQuebrada.Api.Services;

public class RiskEngine
{
    public Riesgo Calcular(Quebrada q, double mm3h, double mm6h)
    {
        var f3 = Math.Clamp(mm3h / 30.0, 0, 1);   // 30 mm en 3 h = extremo
        var f6 = Math.Clamp(mm6h / 50.0, 0, 1);   // 50 mm en 6 h = extremo
        var puntaje = Math.Round(f3 * 0.5 + f6 * 0.3 + q.Pendiente * 0.2, 2);

        var nivel = puntaje switch
        {
            >= 0.75 => "rojo",
            >= 0.55 => "naranja",
            >= 0.35 => "amarillo",
            _ => "verde"
        };

        return new Riesgo(q.Nombre, q.Lat, q.Lon, mm3h, mm6h, nivel, puntaje);
    }
}
