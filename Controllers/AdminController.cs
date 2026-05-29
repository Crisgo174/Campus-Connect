using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // The high-level view for Admins
        public IActionResult Dashboard()
        {
            // Security: Kick out anyone who isn't an admin
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Index", "Home");

            var events = _context.Events.ToList();
            ViewBag.AdminName = HttpContext.Session.GetString("UserName");
            
            return View(events);
        }

        // See exactly who is going to which event
        public IActionResult ViewRegistrations(int id)
        {
            var eventWithPeople = _context.Events
                .FirstOrDefault(e => e.Id == id);

            // Assuming you have a Join table/list for registrations
            // For now, let's just pass the event name to the view
            ViewBag.EventTitle = eventWithPeople?.Title;
            
            return View(); 
        }

        [HttpPost]
        public IActionResult DeleteEvent(int id)
        {
            var ev = _context.Events.Find(id);
            if (ev != null)
            {
                _context.Events.Remove(ev);
                _context.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }
        
        
        // Logic for posting a global announcement
        [HttpPost]
        public IActionResult PostAnnouncement(string content)
        {
            // You can save this to a new Announcements table 
            // or post it as a "System" post in CommunityPosts
            _context.CommunityPosts.Add(new CommunityPost
            {
                Content = "[ANNOUNCEMENT]: " + content,
                UserEmail = "ADMIN",
                CreatedAt = DateTime.Now
            });
            _context.SaveChanges();
            return RedirectToAction("Dashboard");
        }
    }
}