using Microsoft.AspNetCore.Mvc;
using Soqia_Application.Data;

namespace Saqya_Web_Application.Components
{
    public class ChatListViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ChatListViewComponent(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public IViewComponentResult Invoke()
        {
            var username = _httpContextAccessor.HttpContext?.Session.GetString("Username");

            List<string> drivers = new();

            if (!string.IsNullOrEmpty(username))
            {
                drivers = _context.ChatMessages
                    .Where(m => m.Sender == username || m.Receiver == username)
                    .Select(m => m.Sender == username ? m.Receiver : m.Sender)
                    .Where(name => name != null)
                    .Distinct()
                    .Cast<string>()
                    .ToList();
            }

            return View(drivers);
        }
    }
}
