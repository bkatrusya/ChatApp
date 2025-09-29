namespace ChatApp.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Picture { get; set; }

        public ICollection<GroupRelation> Members { get; set; }
        public ICollection<Message> GroupMessages { get; set; }
    }
}