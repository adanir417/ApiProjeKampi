namespace ApiProjeKampi.WebUI.Dtos.NotificationDtos
{
    public class ResultNotificationDto
    {
        public int NotificationId { get; set; }
        public string NotificationDescription { get; set; }
        public DateTime NotificationDateTime { get; set; }
        public string IconUrl { get; set; }
        public bool IsRead { get; set; }
    }
}
