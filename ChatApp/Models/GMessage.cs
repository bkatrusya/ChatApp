namespace ChatApp.Models
{
    public class GMessage
    {
        public int Id { get; set; }

        public int MessageId { get; set; }
        public Message Message { get; set; }

        public int GroupId { get; set; }
        public Group Group { get; set; }
    }
}