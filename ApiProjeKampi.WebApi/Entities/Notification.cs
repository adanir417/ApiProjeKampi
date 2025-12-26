namespace ApiProjeKampi.WebApi.Entities
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public string NotificationDescription { get; set; }
        public DateTime NotificationDateTime { get; set; }
        public string IconUrl { get; set; }
        public bool IsRead { get; set; }
        
    }
}
