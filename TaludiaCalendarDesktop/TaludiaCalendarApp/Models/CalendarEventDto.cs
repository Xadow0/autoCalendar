namespace TaludiaCalendarApp.Models
{
    public class CalendarEventDto
    {
        public string Title { get; set; } = string.Empty;
        public DateTime InitDate { get; set; }
        public DateTime EndDate { get; set; }
        public string InitHour { get; set; } = string.Empty;
        public string EndHour { get; set; } = string.Empty;

        /// <summary>True cuando el evento carece de hora — es de todo el día.</summary>
        public bool Allday { get; set; }
    }
}