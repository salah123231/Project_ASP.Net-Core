using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Soqia_Application.Data;


namespace Soqia_Application.Controllers
{
    public class ChatController(ApplicationDbContext context) : Controller
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<IActionResult> Conversations()
        {
            var currentUser = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(currentUser))
                return RedirectToAction("Login", "Account");

            var drivers = await _context.ChatMessages
                .Where(m => m.Sender == currentUser || m.Receiver == currentUser)
                .Select(m => m.Sender == currentUser ? m.Receiver : m.Sender)
                .Distinct()
                .ToListAsync();

            return View("Conversations", drivers);
        }

        public async Task<IActionResult> MessagesWithDriver(string driver)
        {
            var currentUser = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(currentUser))
                return RedirectToAction("Login", "Account");

            var messages = await _context.ChatMessages
                .Where(m => (m.Sender == currentUser && m.Receiver == driver) ||
                            (m.Sender == driver && m.Receiver == currentUser))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            ViewBag.Receiver = driver;
            ViewBag.CurrentUser = currentUser;

            return View(messages);
        }
    }
}
