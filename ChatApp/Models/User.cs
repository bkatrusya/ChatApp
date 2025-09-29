namespace ChatApp.Models
{
    public class User
    {
        public int Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Photo { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public ICollection<GroupRelation>? GroupRelations { get; set; }
        public ICollection<Message>? SentMessages { get; set; }
        public ICollection<UMessage>? ReceivedPrivateMessages { get; set; }
    }
}