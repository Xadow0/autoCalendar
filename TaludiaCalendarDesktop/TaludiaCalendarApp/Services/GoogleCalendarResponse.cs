using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TaludiaCalendarApp.Services
{
    public class GoogleCalendarResponse
    {
        [JsonPropertyName("Items")]
        public List<GoogleCalendarEvent>? Items { get; set; }
    }

    public class GoogleCalendarEvent
    {
        [JsonPropertyName("Summary")]
        public string? Summary { get; set; }

        [JsonPropertyName("Start")]
        public GoogleCalendarEventDate? Start { get; set; }

        [JsonPropertyName("End")]
        public GoogleCalendarEventDate? End { get; set; }
    }

    public class GoogleCalendarEventDate
    {
        // Presente cuando es un evento de TODO el día
        [JsonPropertyName("Date")]
        public string? Date { get; set; }

        // Presente cuando el evento TIENE hora
        [JsonPropertyName("DateTime")]
        public string? DateTime { get; set; }
    }
}

