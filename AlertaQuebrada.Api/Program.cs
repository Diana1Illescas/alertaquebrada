using AlertaQuebrada.Api.Models;
using AlertaQuebrada.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient<OpenMeteoClient>();
builder.Services.AddSingleton<RiskEngine>();

// === AGENTE: servicios (aqui va una linea del companero del agente) ===
// === BOT: servicios (aqui van dos lineas del companero del bot) ===

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// Coordenadas APROXIMADAS: verificalas en Google Maps
var quebradas = new List<Quebrada>
{
    new("Quebrada Ortega",     -0.2201, -78.5123, 0.8),
    new("Quebrada El Batán",   -0.1800, -78.4800, 0.6),
    new("Quebrada Rumipamba",  -0.1850, -78.4900, 0.7),
    new("Quebrada Machángara", -0.2300, -78.5000, 0.5),
};

// GET /api/riesgo              -> datos reales
// GET /api/riesgo?simular=true -> "simular tormenta" para la demo
app.MapGet("/api/riesgo", async (OpenMeteoClient om, RiskEngine motor, bool? simular) =>
{
    var resultado = new List<Riesgo>();
    foreach (var q in quebradas)
    {
        var (mm3h, mm6h) = simular == true
            ? (32.0, 45.0)
            : await om.GetLluviaAsync(q.Lat, q.Lon);
        resultado.Add(motor.Calcular(q, mm3h, mm6h));
    }
    return Results.Ok(resultado);
});

// === AGENTE: endpoints (aqui van dos endpoints del companero del agente) ===

app.Run();

// === AGENTE: record ChatReq (aqui va una linea del companero del agente) ===
