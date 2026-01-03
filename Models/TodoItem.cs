namespace gorselodev3.Models;

public class TodoItem
{
    public string? Id { get; set; }
    public required string Title { get; set; }
    public string? Detail { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public bool IsCompleted { get; set; }
}
