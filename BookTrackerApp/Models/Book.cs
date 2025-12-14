namespace BookTrackerApp.Models;

public class Book
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public bool IsRead { get; set; }
    public int Rating { get; set; }
}
