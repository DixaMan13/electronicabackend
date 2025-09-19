
public class User
{
    public int UserId { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }  // (hashed in real apps)
    public string Role { get; set; }      // "Participant", "Admin", "Speaker"
}
