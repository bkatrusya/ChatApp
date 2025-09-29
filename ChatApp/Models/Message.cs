using System;

namespace ChatApp.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public DateTime Date { get; set; }
        public string Picture { get; set; }

        public int UserSenderId { get; set; }
        public User Sender { get; set; }

        public int? ReceiverId { get; set; } // null, якщо групове
        public int? GroupId { get; set; }    // null, якщо приватне

        public ICollection<GMessage> GMessages { get; set; }
        public ICollection<UMessage> UMessages { get; set; }
    }
}