using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Soqia_Application.Data;
using Soqia_Application.Models;


public class NotificationController : Controller
{
    private readonly ApplicationDbContext _context;

    public NotificationController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> GetUnread()
    {
        var username = HttpContext.Session.GetString("Username");
        var notifications = await _context.Notifications
            .Where(n => n.Receiver == username && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return PartialView("_NotificationDropdown", notifications);
    }

    [HttpPost]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var username = HttpContext.Session.GetString("Username");
        var notifs = await _context.Notifications
            .Where(n => n.Receiver == username && !n.IsRead)
            .ToListAsync();

        foreach (var n in notifs)
            n.IsRead = true;

        await _context.SaveChangesAsync();
        return Ok();
    }
    [HttpPost]
    public async Task<IActionResult> Create(DeliveryTask task)
    {
        if (ModelState.IsValid)
        {
            _context.Add(task);

            var driver = await _context.Drivers.FindAsync(task.DriverId);
            if (driver != null)
            {
                var notification = new Notification
                {
                    Receiver = driver.Name, 
                    Message = $"تم تعيينك لتوصيل الطلب رقم {task.OrderId}.",
                    CreatedAt = DateTime.Now
                };
                _context.Notifications.Add(notification);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Drivers = _context.Drivers.ToList();
        ViewBag.Orders = _context.Orders.ToList();
        return View(task);
    }

}
