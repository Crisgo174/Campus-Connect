using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class DashboardViewModel
    {
        public List<Event> Events { get; set; } = new();
        public List<UserCalendarEvent> Calendar { get; set; } = new();
        public List<CommunityPost> Posts { get; set; } = new();
    }
}