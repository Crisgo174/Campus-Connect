using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CommunityController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommunityController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= REDIRECT (NO SEPARATE VIEW) =================
        public IActionResult Index()
        {
            return RedirectToAction("HomePage", "Home");
        }

        // ================= CREATE POST =================
        [HttpPost]
        public IActionResult CreatePost(string content)
        {
            try
            {
                var email = HttpContext.Session.GetString("UserEmail");

                if (string.IsNullOrWhiteSpace(email))
                    return RedirectToAction("Index", "Home");

                if (string.IsNullOrWhiteSpace(content))
                {
                    TempData["Error"] = "Post cannot be empty.";
                    return RedirectToAction("HomePage", "Home");
                }

                var post = new CommunityPost
                {
                    Content = content.Trim(),
                    UserEmail = email,
                    CreatedAt = DateTime.Now
                };

                _context.CommunityPosts.Add(post);
                _context.SaveChanges();

                TempData["Success"] = "Post published successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error saving post: " + ex.Message;
            }

            return RedirectToAction("HomePage", "Home");
        }
    }
}