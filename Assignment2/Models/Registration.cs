using Assignment2.Models;

public class Registration
{
    public int Id { get; set; }
    public DateTime RegistrationDateTime { get; set; }
    public string? Note { get; set; }

    public int AttendeeId { get; set; }
    public Attendee Attendee { get; set; }

    public int EventId { get; set; }
    public Event Event { get; set; }
}