using System.Globalization;
using System.Text.Json;

namespace AlertaQuebrada.Api.Services;

public class OpenMeteoClient(HttpClient http)
{
    public async Task<(double mm3h, double mm6h)> GetLluviaAsync(double lat, double lon)
    {
        var ci = CultureInfo.InvariantCulture;
        var url = "https://api.open-meteo.com/v1/forecast" +
                  $"?latitude={lat.ToString(ci)}&longitude={lon.ToString(ci)}" +
                  "&hourly=precipitation&past_days=1&forecast_days=2" +
                  "&timezone=America%2FGuayaquil";

        using var stream = await http.GetStreamAsync(url);
        using var doc = await JsonDocument.ParseAsync(stream);
        var hourly = doc.RootElement.GetProperty("hourly");

        var times = hourly.GetProperty("time").EnumerateArray()
            .Select(x => x.GetString()!).ToList();
        var rain = hourly.GetProperty("precipitation").EnumerateArray()
            .Select(x => x.ValueKind == JsonValueKind.Null ? 0.0 : x.GetDouble())
            .ToList();

        // Hora actual de Ecuador (UTC-5), redondeada a la hora
        var ahora = DateTime.UtcNow.AddHours(-5).ToString("yyyy-MM-dd'T'HH':00'", ci);
        var i = times.IndexOf(ahora);
        if (i < 0) i = 24; // plan B

        double mm3h = 0, mm6h = 0;
        for (int k = Math.Max(0, i - 2); k <= i; k++) mm3h += rain[k];
        for (int k = i + 1; k <= Math.Min(rain.Count - 1, i + 6); k++) mm6h += rain[k];

        return (Math.Round(mm3h, 1), Math.Round(mm6h, 1));
    }
}
