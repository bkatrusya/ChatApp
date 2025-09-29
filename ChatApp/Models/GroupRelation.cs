namespace ChatApp.Models
{
    public class GroupRelation
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int GroupId { get; set; }
        public Group Group { get; set; }

        public string UserStatus { get; set; } 
    }
}