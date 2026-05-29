namespace WebApplication1.Models
{
    public class Event
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime EventDate { get; set; }

        public string Details { get; set; } = string.Empty;

        // ⭐ NEW: who created the event
        public string CreatedBy { get; set; } = string.Empty;
    }
}