namespace ChatApp.Models
{
    public class UMessage
    {
        public int Id { get; set; }

        public int MessageId { get; set; }
        public Message Message { get; set; }

        public int UserReceivedId { get; set; }
        public User UserReceived { get; set; }
    }
}