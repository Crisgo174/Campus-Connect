using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Controllers
{
    public class CalendarController(ApplicationDbContext context) : Controller
    {
        // 1. VIEW MY CALENDAR
        // URL: /Calendar/Index
        public IActionResult Index()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email)) return RedirectToAction("Index", "Home");

            var myEvents = context.UserCalendarEvents
                .Where(c => c.UserEmail == email)
                .Include(c => c.Event)
                .Select(c => c.Event)
                .ToList() ?? new List<Event>();

            return View(myEvents);
        }

        // 2. ADD TO CALENDAR (Register)
        // Updated parameter to 'id' to stay consistent with Remove and Home links
        // URL: /Calendar/Add?id=4
        public IActionResult Add(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (userId == null || string.IsNullOrEmpty(userEmail)) 
                return RedirectToAction("Index", "Home");

            // Check if user is already registered to prevent duplicates
            var alreadyRegistered = context.EventRegistrations
                .Any(r => r.EventId == id && r.UserId == userId);

            if (!alreadyRegistered)
            {
                // Save for Admin Visibility
                context.EventRegistrations.Add(new EventRegistration 
                { 
                    EventId = id, 
                    UserId = (int)userId,
                    RegistrationDate = DateTime.Now 
                });

                // Save for Student "My Calendar" View
                context.UserCalendarEvents.Add(new UserCalendarEvent 
                { 
                    EventId = id, 
                    UserEmail = userEmail 
                });

                context.SaveChanges();
            }

            // Redirect back to the Calendar view
            return RedirectToAction("Index");
        }

        // 3. REMOVE FROM CALENDAR (Unregister)
        // URL: /Calendar/Remove?id=4
        public IActionResult Remove(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var userEmail = HttpContext.Session.GetString("UserEmail");

            if (userId == null || string.IsNullOrEmpty(userEmail)) 
                return RedirectToAction("Index", "Home");

            // Remove from Student's private calendar table
            var calendarEntry = context.UserCalendarEvents
                .FirstOrDefault(c => c.EventId == id && c.UserEmail == userEmail);
            
            if (calendarEntry != null) 
                context.UserCalendarEvents.Remove(calendarEntry);

            // Remove from Admin's registration tracking table
            var registration = context.EventRegistrations
                .FirstOrDefault(r => r.EventId == id && r.UserId == userId);
            
            if (registration != null) 
                context.EventRegistrations.Remove(registration);

            context.SaveChanges();

            // Refresh the calendar page
            return RedirectToAction("Index");
        }
    }
}