namespace uppgift.Entity;

public class Todo
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Object { get; set; }

    public string UserId { get; set; } = "";
    public User? User { get; set; }
}
