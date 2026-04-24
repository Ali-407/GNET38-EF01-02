namespace Assignment2.Models
{
    public class Badge
    {
        public int Id { get; set; }
        public DateTime IssueDate { get; set; }
        public string Tier { get; set; } = string.Empty;

        // FK
        public int AttendeeId { get; set; }
        public Attendee Attendee { get; set; }
    }
}