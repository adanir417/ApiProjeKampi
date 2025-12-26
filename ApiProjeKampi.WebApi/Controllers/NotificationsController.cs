using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly ApiContext _context;

        public NotificationsController(ApiContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetNotifications()
        {
            // Simulate fetching notifications from the database
            var notifications = _context.Notifications.ToList();
            return Ok(notifications);
        }

        [HttpPost]
        public IActionResult CreateNotification([FromBody] Notification notification)
        {
            if (notification == null)
            {
                return BadRequest("Notification cannot be null.");
            }
            // Simulate adding the notification to the database
            _context.Notifications.Add(notification);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetNotifications), new { id = notification.NotificationId }, notification);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteNotification(int id)
        {
            // Simulate finding the notification by id
            var notification = _context.Notifications.FirstOrDefault(n => n.NotificationId == id);
            if (notification == null)
            {
                return NotFound("Notification not found.");
            }
            // Simulate removing the notification from the database
            _context.Notifications.Remove(notification);
            _context.SaveChanges();
            return NoContent();
        }
        [HttpPut("{id}")]
        public IActionResult UpdateNotification(int id, [FromBody] Notification updatedNotification)
        {
            if (updatedNotification == null)
            {
                return BadRequest("Updated notification cannot be null.");
            }
            // Simulate finding the notification by id
            var notification = _context.Notifications.FirstOrDefault(n => n.NotificationId == id);
            if (notification == null)
            {
                return NotFound("Notification not found.");
            }
            // Simulate updating the notification
            notification.NotificationDescription = updatedNotification.NotificationDescription;
            notification.NotificationDateTime = updatedNotification.NotificationDateTime;
            notification.IsRead = updatedNotification.IsRead;
            notification.IconUrl = updatedNotification.IconUrl;
            _context.SaveChanges();
            return NoContent();
        }

    }
}
