using AlertaQuebrada.Api.Models;
using AlertaQuebrada.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient<OpenMeteoClient>();
builder.Services.AddSingleton<RiskEngine>();
builder.Services.AddHttpClient<AgenteService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var quebradas = new List<Quebrada>
{
    new("Quebrada Ortega",     -0.2201, -78.5123, 0.8),
    new("Quebrada El Batan",   -0.1800, -78.4800, 0.6),
    new("Quebrada Rumipamba",  -0.1850, -78.4900, 0.7),
    new("Quebrada Machangara", -0.2300, -78.5000, 0.5),
};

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

app.MapPost("/api/alerta", async (Riesgo r, AgenteService ag) =>
    Results.Ok(new { texto = await ag.GenerarAlertaAsync(r) }));

app.MapPost("/api/chat", async (ChatReq req, AgenteService ag) =>
    Results.Ok(new { texto = await ag.ChatAsync(req.Pregunta, req.Riesgos) }));

app.Run();

record ChatReq(string Pregunta, List<Riesgo> Riesgos);
