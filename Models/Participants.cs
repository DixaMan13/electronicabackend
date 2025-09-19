// Models/Participant.cs
public class Participant
{
    public int ParticipantId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }

    public int UserId { get; set; }   // FK → Users table
    public User User { get; set; }
}
