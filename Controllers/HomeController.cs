using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Data;

namespace WebApplication1.Controllers;

public class HomeController(ApplicationDbContext context) : Controller
{
    
    // AUTHENTICATION (LOGIN & SIGNUP)
    

    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult HomeIndex(string username, string password)
    {
        var user = context.Users.FirstOrDefault(u => u.Email == username && u.Password == password);
        if (user == null) { ViewBag.Message = "Invalid credentials"; return View("Index"); }

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.FirstName);
        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetString("UserRole", user.Role);

        return user.Role == "Admin" ? RedirectToAction("AdminDashboard") : RedirectToAction("HomePage");
    }

    public IActionResult SignUp() => View();

    [HttpPost]
    public IActionResult SignUp(string firstname, string lastname, string email, string password, string confirmPassword)
    {
        if (password != confirmPassword) { ViewBag.Message = "Passwords do not match!"; return View(); }

        if (context.Users.Any(u => u.Email == email)) { ViewBag.Message = "Email already registered!"; return View(); }

        context.Users.Add(new User { FirstName = firstname, LastName = lastname, Email = email, Password = password, Role = "Student" });
        context.SaveChanges();
        return RedirectToAction("Index");
    }
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }
   
    // STUDENT SECTION (HOME & EVENTS)
   

    public IActionResult HomePage()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return RedirectToAction("Index");

        ViewBag.UserEvents = context.EventRegistrations.Where(r => r.UserId == userId).Select(r => r.EventId).ToList();
        ViewBag.Posts = context.CommunityPosts.Include(p => p.Replies).OrderByDescending(p => p.CreatedAt).ToList();
        ViewBag.UserName = HttpContext.Session.GetString("UserName");

        return View(context.Events.OrderBy(e => e.EventDate).ToList());
    }

    public IActionResult RegisterForEvent(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var email = HttpContext.Session.GetString("UserEmail");
        if (userId == null) return RedirectToAction("Index");

        if (!context.EventRegistrations.Any(r => r.EventId == id && r.UserId == userId))
        {
            context.EventRegistrations.Add(new EventRegistration { EventId = id, UserId = (int)userId });
            context.UserCalendarEvents.Add(new UserCalendarEvent { EventId = id, UserEmail = email });
            context.SaveChanges();
        }
        return RedirectToAction("HomePage");
    }

    public IActionResult UnregisterFromEvent(int id)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var email = HttpContext.Session.GetString("UserEmail");
        if (userId == null) return RedirectToAction("Index");

        var reg = context.EventRegistrations.FirstOrDefault(r => r.EventId == id && r.UserId == userId);
        if (reg != null) context.EventRegistrations.Remove(reg);

        var cal = context.UserCalendarEvents.FirstOrDefault(c => c.EventId == id && c.UserEmail == email);
        if (cal != null) context.UserCalendarEvents.Remove(cal);

        context.SaveChanges();
        return RedirectToAction("HomePage");
    }

    
    // SUPPORT & COMMUNITY
    

    public IActionResult Support()
    {
        var email = HttpContext.Session.GetString("UserEmail");
        if (string.IsNullOrEmpty(email)) return RedirectToAction("Index");
        return View(context.SupportTickets.Where(t => t.UserEmail == email).OrderByDescending(t => t.CreatedAt).ToList());
    }

    [HttpPost]
    public IActionResult SubmitTicket(string message)
    {
        var email = HttpContext.Session.GetString("UserEmail");
        if (string.IsNullOrEmpty(email) || string.IsNullOrWhiteSpace(message)) return RedirectToAction("Support");
        context.SupportTickets.Add(new SupportTicket { UserEmail = email, Message = message, CreatedAt = DateTime.Now });
        context.SaveChanges();
        return RedirectToAction("Support");
    }

    [HttpPost]
    public IActionResult CreatePost(string content)
    {
        var email = HttpContext.Session.GetString("UserEmail");
        if (string.IsNullOrEmpty(email) || string.IsNullOrWhiteSpace(content)) return RedirectToAction("HomePage");
        context.CommunityPosts.Add(new CommunityPost { Content = content, UserEmail = email, CreatedAt = DateTime.Now });
        context.SaveChanges();
        return RedirectToAction("HomePage");
    }

    [HttpPost]
    public IActionResult CreateReply(int postId, string replyContent)
    {
        var email = HttpContext.Session.GetString("UserEmail");
        if (string.IsNullOrEmpty(email) || string.IsNullOrWhiteSpace(replyContent)) return RedirectToAction("HomePage");
        context.CommunityReplies.Add(new CommunityReply { PostId = postId, UserEmail = email, Content = replyContent, CreatedAt = DateTime.Now });
        context.SaveChanges();
        return RedirectToAction("HomePage");
    }

    
    // ADMIN SECTION (DASHBOARD & CRUD)
   

    public IActionResult AdminDashboard()
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin") return RedirectToAction("Index");
        ViewBag.TicketCount = context.SupportTickets.Count(t => string.IsNullOrEmpty(t.AdminResponse));
        ViewBag.RegistrationCount = context.EventRegistrations.Count();
        ViewBag.AllEvents = context.Events.OrderBy(e => e.EventDate).ToList();
        ViewBag.TotalEventCount = context.Events.Count();
        return View(context.Events.OrderByDescending(e => e.EventDate).ToList());
    }

    [HttpPost]
    public IActionResult CreateEvent(Event newEvent)
    {
        context.Events.Add(newEvent);
        context.SaveChanges();
        TempData["SuccessMessage"] = "Event successfully posted!";
        return RedirectToAction("AdminDashboard");
    }

    [HttpPost]
    public IActionResult UpdateEvent(int id, string title, string details, DateTime eventDate)
    {
        var ev = context.Events.Find(id);
        if (ev != null) { ev.Title = title; ev.Details = details; ev.EventDate = eventDate; context.SaveChanges(); TempData["SuccessMessage"] = "Event updated!"; }
        return RedirectToAction("AdminDashboard");
    }

    public IActionResult RemoveEvent(int id)
    {
        var ev = context.Events.Find(id);
        if (ev != null) { context.Events.Remove(ev); context.SaveChanges(); TempData["SuccessMessage"] = "Event removed."; }
        return RedirectToAction("AdminDashboard");
    }

    public IActionResult SupportTickets()
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin") return RedirectToAction("Index");
        var allTickets = context.SupportTickets.OrderByDescending(t => t.CreatedAt).ToList();
        ViewBag.TicketCount = allTickets.Count(t => string.IsNullOrEmpty(t.AdminResponse));
        return View(allTickets);
    }

    [HttpPost]
    public IActionResult AdminReply(int ticketId, string reply)
    {
        var ticket = context.SupportTickets.Find(ticketId);
        if (ticket != null) { ticket.AdminResponse = reply; context.SaveChanges(); }
        return RedirectToAction("SupportTickets");
    }
}