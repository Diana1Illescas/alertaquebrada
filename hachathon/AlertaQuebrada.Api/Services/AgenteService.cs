using System.Text;
using System.Text.Json;
using AlertaQuebrada.Api.Models;

namespace AlertaQuebrada.Api.Services;

public class AgenteService(HttpClient http, IConfiguration cfg)
{
    const string Sistema =
        "Eres un agente de alerta temprana de inundaciones y deslaves en quebradas de Quito. " +
        "Responde en espanol simple, maximo 4 lineas: nivel de riesgo, que hacer y a donde ir. " +
        "Usa SOLO los datos recibidos; no inventes cifras. Si el nivel es rojo, indica evacuar.";

    public Task<string> GenerarAlertaAsync(Riesgo r) =>
        PreguntarAsync(Sistema, JsonSerializer.Serialize(r), Plantilla(r));

    public Task<string> ChatAsync(string pregunta, List<Riesgo> riesgos) =>
        PreguntarAsync(Sistema + " Contexto actual: " + JsonSerializer.Serialize(riesgos),
                       pregunta, "No puedo consultar al asistente ahora. Llama al 911 si hay peligro.");

    async Task<string> PreguntarAsync(string sistema, string usuario, string respaldo)
    {
        var key = cfg["Anthropic:ApiKey"];
        if (string.IsNullOrWhiteSpace(key)) return respaldo;

        try
        {
            var body = new
            {
                model = cfg["Anthropic:Model"] ?? "claude-sonnet-5-5",
                max_tokens = 300,
                system = sistema,
                messages = new[] { new { role = "user", content = usuario } }
            };
            var req = new HttpRequestMessage(HttpMethod.Post, "https://api.anthropic.com/v1/messages")
            { Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json") };
            req.Headers.Add("x-api-key", key);
            req.Headers.Add("anthropic-version", "2023-06-01");
            var resp = await http.SendAsync(req);
            resp.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("content")[0].GetProperty("text").GetString() ?? respaldo;
        }
        catch
        {
            return respaldo;
        }
    }

    static string Plantilla(Riesgo r) =>
        $"Riesgo {r.Nivel.ToUpper()} en {r.Quebrada}. Lluvia ultimas 3 h: {r.Lluvia_mm_3h} mm; " +
        $"proximas 6 h: {r.Pronostico_mm_6h} mm. " +
        (r.Nivel is "rojo" or "naranja" ? "Alejese de la quebrada y suba a zona alta." : "Mantengase atento.");
}
