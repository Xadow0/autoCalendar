using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using TaludiaCalendarApp.Models;

namespace TaludiaCalendarApp.Services
{
    public class CalendarService
    {
        private readonly HttpClient _httpClient = new();
        private readonly ILogger? _logger;

        public CalendarService(ILogger? logger = null) => _logger = logger;

        public async Task<List<CalendarEventDto>> FetchEventsAsync(DateTime date)
        {
            try
            {
                string url = $"http://localhost:5256/calendar/events?date={date:yyyy-MM-dd}";
                var resp = await _httpClient.GetAsync(url);
                resp.EnsureSuccessStatusCode();
                var json = await resp.Content.ReadAsStringAsync();
                _logger?.LogInformation("Respuesta del servidor: {Json}", json);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var googleResp = JsonSerializer.Deserialize<GoogleCalendarResponse>(json, options);

                foreach (var item in googleResp.Items)
                {
                    Console.WriteLine($"Evento: {item.Summary}, Inicio: {item.Start?.DateTime ?? item.Start?.Date}");
                }

                if (googleResp?.Items == null || googleResp.Items.Count == 0)
                {
                    _logger?.LogWarning("No se encontraron eventos en la respuesta");
                    return new();
                }

                var eventos = googleResp.Items
                    .Where(e => e.Start != null && e.End != null)
                    .Select(e =>
                    {
                        bool allDay = !string.IsNullOrEmpty(e.Start!.Date); // «Date» presente ? all?day

                        // Parseo robusto: Date   ? 00:00:00   | DateTime ? conserva hora
                        DateTime inicio = allDay
                            ? DateTime.Parse(e.Start.Date!, CultureInfo.InvariantCulture)
                            : DateTime.Parse(e.Start.DateTime!, null, DateTimeStyles.RoundtripKind);

                        DateTime fin = allDay
                            ? DateTime.Parse(e.End!.Date!, CultureInfo.InvariantCulture)
                            : DateTime.Parse(e.End!.DateTime!, null, DateTimeStyles.RoundtripKind);

                        return new CalendarEventDto
                        {
                            Title = e.Summary ?? "Sin título",
                            InitDate = inicio.Date,
                            EndDate = fin.Date,
                            InitHour = allDay ? "" : inicio.ToString("HH:mm"),
                            EndHour = allDay ? "" : fin.ToString("HH:mm"),
                            Allday = allDay
                        };
                    })
                    .ToList();

                _logger?.LogInformation("Eventos mapeados para la fecha {Date}: {Count}",
                     date.ToString("yyyy-MM-dd"), eventos.Count);

                return eventos;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al obtener eventos para la fecha {Date}", date);
                throw;
            }
        }
    }
}
