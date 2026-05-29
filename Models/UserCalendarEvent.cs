namespace WebApplication1.Models
{
    public class UserCalendarEvent
    {
        public int Id { get; set; }

        public string UserEmail { get; set; } = string.Empty;

        public int EventId { get; set; }

        public Event? Event { get; set; }
    }
}