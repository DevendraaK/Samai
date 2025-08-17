using Microsoft.Identity.Client;

namespace Samai.Models
{
    public class Notification
    {
        public string NotificationId { get; set; }
        public string NotificationText { get; set; }
        public string NotificationVisibleToManager { get; set; }
        public string NotificationVisibleToAdmin { get; set; }
        public string NotificationVisibleToAdmin1 { get; set; }
        public string NotificationVisibleToAdmin2 { get; set; }

        public string? NotificationVisiibleToEmployee {  get; set; } 
        public string? IsRead4 {  get; set; }   
        public string? IsRead5 {  get; set; }   

        public string IsRead { get; set; }
        public string IsRead1 { get; set; }
        public string IsRead2 { get; set; }

    }
}
