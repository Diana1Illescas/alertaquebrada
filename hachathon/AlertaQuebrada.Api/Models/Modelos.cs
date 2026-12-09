namespace AlertaQuebrada.Api.Models;

public record Quebrada(string Nombre, double Lat, double Lon, double Pendiente);

public record Riesgo(
    string Quebrada, double Lat, double Lon,
    double Lluvia_mm_3h, double Pronostico_mm_6h,
    string Nivel, double Puntaje);
