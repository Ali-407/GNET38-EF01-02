namespace Assignment2.Models
{
    public class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;
        public string? CompanyName { get; set; }
        public bool IsVerified { get; set; }

        public OrganizerProfile Profile { get; set; }
        public List<Event> Events { get; set; } 
    }
}